using Menro.Application.Features.Foods.Helpers;
using Menro.Application.Common.Interfaces;
using Menro.Application.Common.Media;
using Menro.Application.Features.Cart.DTOs;
using Menro.Application.Features.Cart.Services.Interfaces;
using Menro.Domain.Entities;
using Menro.Domain.Interfaces;

namespace Menro.Application.Features.Cart.Services.Implementations
{
    public class CartService : ICartService
    {
        private static readonly TimeSpan CartLifetime = TimeSpan.FromHours(2);

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartIdentityAccessor _identity;
        private readonly IMediaStorageProvider _mediaStorage;

        public CartService(IUnitOfWork unitOfWork, ICartIdentityAccessor identity, IMediaStorageProvider mediaStorage)
        {
            _unitOfWork = unitOfWork;
            _identity = identity;
            _mediaStorage = mediaStorage;
        }

        private (string? userId, string? guestToken) ResolveIdentity()
        {
            var userId = _identity.UserId;
            var guestToken = string.IsNullOrWhiteSpace(userId) ? _identity.GuestToken : null;

            if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(guestToken))
                throw new Exception("Cart identity missing. Guest requests must send the X-Guest-Cart-Id header.");

            return (userId, guestToken);
        }

        private async Task<Domain.Entities.Cart?> GetLiveCartAsync(CancellationToken ct)
        {
            var (userId, guestToken) = ResolveIdentity();
            var cart = await _unitOfWork.Cart.GetActiveCartAsync(userId, guestToken, ct);
            if (cart == null) return null;

            if (cart.UpdatedAt < DateTime.UtcNow - CartLifetime)
            {
                await _unitOfWork.Cart.RemoveCartAsync(cart, ct);
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                return null;
            }

            return cart;
        }

        public async Task<CartDto> GetCartAsync(CancellationToken ct = default)
        {
            var cart = await GetLiveCartAsync(ct);
            return await MapAsync(cart);
        }

        public async Task<CartOperationResultDto> SetItemAsync(SetCartItemRequestDto dto, CancellationToken ct = default)
        {
            if (dto.Quantity == 0)
            {
                var current = await GetLiveCartAsync(ct);
                if (current == null) return new CartOperationResultDto { Cart = new CartDto() };
                var line = current.Items.FirstOrDefault(i => i.FoodId == dto.FoodId && i.FoodVariantId == dto.VariantId);
                if (line != null) { current.Items.Remove(line); await _unitOfWork.Cart.RemoveCartItemAsync(line, ct); }
                if (current.Items.Count == 0) await _unitOfWork.Cart.RemoveCartAsync(current, ct);
                current.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                return new CartOperationResultDto { Cart = await MapAsync(current) };
            }
            var food = await _unitOfWork.Food.GetFoodWithVariantsAsync(dto.FoodId)
                ?? throw new Exception("غذا یافت نشد.");

            var variant = FoodSelection.ResolveVariant(food, dto.VariantId);
            if (dto.Quantity < 0) throw new InvalidOperationException("تعداد غذا معتبر نیست.");

                var validAddonIds = FoodSelection.AvailableAddons(food, variant).Select(a => a.Id).ToHashSet();
                if (dto.Addons.Any(a => a.Quantity <= 0 || !validAddonIds.Contains(a.FoodAddonId)) || dto.Addons.Select(a => a.FoodAddonId).Distinct().Count() != dto.Addons.Count)
                    throw new InvalidOperationException("مخلفات یا تعداد انتخاب‌شده معتبر نیست.");

            var cart = await GetLiveCartAsync(ct);

            if (dto.Quantity > 0 && cart != null && cart.RestaurantId != food.RestaurantId)
            {
                if (!dto.ConfirmRestaurantSwitch)
                {
                    return new CartOperationResultDto
                    {
                        RequiresConfirmation = true,
                        ConflictingRestaurantName = cart.Restaurant?.Name,
                        Cart = await MapAsync(cart)
                    };
                }

                await _unitOfWork.Cart.RemoveCartAsync(cart, ct);
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                cart = null;
            }

            if (cart == null)
            {
                if (dto.Quantity <= 0)
                    return new CartOperationResultDto { Cart = new CartDto() };

                var (userId, guestToken) = ResolveIdentity();
                cart = new Domain.Entities.Cart
                {
                    UserId = userId,
                    GuestToken = userId == null ? guestToken : null,
                    RestaurantId = food.RestaurantId,
                };
                await _unitOfWork.Cart.AddCartAsync(cart, ct);
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.FoodId == food.Id && i.FoodVariantId == variant?.Id);

            if (dto.Quantity <= 0)
            {
                if (existingItem != null)
                {
                    cart.Items.Remove(existingItem);
                    await _unitOfWork.Cart.RemoveCartItemAsync(existingItem, ct);
                }
            }
            else
            {
                var extras = (dto.Addons ?? new())
                    .Where(a => a.Quantity > 0 && validAddonIds.Contains(a.FoodAddonId))
                    .Select(a => new CartItemExtra { FoodAddonId = a.FoodAddonId, Quantity = a.Quantity })
                    .ToList();

                if (existingItem != null)
                {
                    existingItem.Quantity = dto.Quantity;
                    existingItem.Extras.Clear();
                    foreach (var e in extras) existingItem.Extras.Add(e);
                }
                else
                {
                    cart.Items.Add(new CartItem
                    {
                        FoodId = food.Id,
                        FoodVariantId = variant?.Id,
                        Quantity = dto.Quantity,
                        Extras = extras
                    });
                }
            }

            if (cart.Items.Count == 0)
            {
                await _unitOfWork.Cart.RemoveCartAsync(cart, ct);
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                return new CartOperationResultDto { Cart = new CartDto() };
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Cart.SaveChangesAsync(ct);

            return new CartOperationResultDto { Cart = await MapAsync(cart) };
        }

        public async Task ClearCartAsync(CancellationToken ct = default)
        {
            var cart = await GetLiveCartAsync(ct);
            if (cart == null) return;

            await _unitOfWork.Cart.RemoveCartAsync(cart, ct);
            await _unitOfWork.Cart.SaveChangesAsync(ct);
        }

        // All prices are int (Toman has no fractional unit). Prices are always
        // recomputed live from Food/Variant/Addon — never trusted from storage.
        private async Task<CartDto> MapAsync(Domain.Entities.Cart? cart)
        {
            if (cart == null || cart.Items.Count == 0)
                return new CartDto();

            var dto = new CartDto
            {
                Id = cart.Id,
                RestaurantId = cart.RestaurantId,
                RestaurantName = cart.Restaurant?.Name,
                RestaurantSlug = cart.Restaurant?.Slug,
                RestaurantLogoUrl = string.IsNullOrWhiteSpace(cart.Restaurant?.LogoImageUrl)
            ? null
            : _mediaStorage.GetUrl(MediaCategory.RestaurantLogo, cart.Restaurant.LogoImageUrl, cart.RestaurantId.ToString()),
                    CreatedAt = cart.CreatedAt,
                    TableCount = cart.Restaurant?.Tables.Count ?? 0,
                    ExpiresAt = cart.UpdatedAt + CartLifetime
            };

            dto.PaymentMethod = cart.Restaurant?.PaymentMethod.ToString() ?? "";

            foreach (var item in cart.Items)
            {
                var food = await _unitOfWork.Food.GetFoodWithVariantsAsync(item.FoodId);
                FoodVariant? variant = null;
                string? invalid = null;
                try
                {
                    if (food == null) throw new InvalidOperationException("این غذا دیگر قابل سفارش نیست.");
                    variant = FoodSelection.ResolveVariant(food, item.FoodVariantId);
                    foreach (var extra in item.Extras) FoodSelection.RequireAddon(FoodSelection.AvailableAddons(food, variant), extra.FoodAddonId);
                }
                catch (InvalidOperationException ex) { invalid = ex.Message; }
                if (invalid != null)
                {
                    dto.Items.Add(new CartItemDto { Id = item.Id, FoodId = item.FoodId, FoodName = item.Food?.Name ?? "غذای ناموجود", VariantId = item.FoodVariantId, VariantName = item.FoodVariant?.Name, Quantity = item.Quantity, IsAvailable = false, ValidationMessage = invalid });
                    dto.Count += item.Quantity;
                    continue;
                }

                var addonDtos = new List<CartItemAddonDto>();

                foreach (var extra in item.Extras)
                {
                    var addon = FoodSelection.AvailableAddons(food, variant).FirstOrDefault(a => a.Id == extra.FoodAddonId);
                    if (addon == null) continue;

                    addonDtos.Add(new CartItemAddonDto
                    {
                        FoodAddonId = addon.Id,
                        Name = addon.Name,
                        ExtraPrice = addon.ExtraPrice,
                        Quantity = extra.Quantity
                    });
                }

                int unitPrice = variant?.Price ?? food.Price;
                int lineTotal = FoodSelection.LineTotal(unitPrice, item.Quantity,
                    addonDtos.Select(addon => (addon.ExtraPrice, addon.Quantity)));
                var availableAddonDtos = FoodSelection.AvailableAddons(food, variant)
                    .Where(a => !a.IsDeleted)
                    .Select(a => new CartItemAddonDto
                    {
                        FoodAddonId = a.Id,
                        Name = a.Name,
                        ExtraPrice = a.ExtraPrice,
                        Quantity = addonDtos.FirstOrDefault(sel => sel.FoodAddonId == a.Id)?.Quantity ?? 0
                    })
                    .ToList();

                dto.Items.Add(new CartItemDto
                {
                    Id = item.Id,
                    FoodId = food.Id,
                    FoodName = food.Name,
                    ImageUrl = string.IsNullOrWhiteSpace(food.ImageUrl)
                        ? null
                        : _mediaStorage.GetUrl(MediaCategory.RestaurantFoodImage, food.ImageUrl, food.Id.ToString(), MediaVariant.Resized),
                    VariantId = variant?.Id,
                    VariantName = variant?.Name,
                    IsDefaultVariant = variant?.IsDefault == true || variant == null,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    LineTotal = lineTotal,
                    Addons = addonDtos,
                    AvailableAddons = availableAddonDtos,
                    Rating = food.AverageRating,
                    Voters = food.VotersCount,
                });

                dto.Total = checked(dto.Total + lineTotal);
                dto.Count += item.Quantity;
            }

            return dto;
        }

        public async Task<CartDto> MergeGuestCartAsync(CancellationToken ct = default)
        {
            var userId = _identity.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                throw new Exception("کاربر لاگین نیست.");

            var guestToken = _identity.GuestToken;
            if (string.IsNullOrWhiteSpace(guestToken))
                return await GetCartAsync(ct);

            var guestCart = await _unitOfWork.Cart.GetActiveCartAsync(null, guestToken, ct);
            if (guestCart == null || guestCart.Items.Count == 0)
                return await GetCartAsync(ct);

            var userCart = await _unitOfWork.Cart.GetActiveCartAsync(userId, null, ct);

            if (userCart == null)
            {
                guestCart.UserId = userId;
                guestCart.GuestToken = null;
                guestCart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                return await MapAsync(guestCart);
            }

            if (userCart.RestaurantId == guestCart.RestaurantId)
            {
                foreach (var gi in guestCart.Items)
                {
                    var existing = userCart.Items.FirstOrDefault(i => i.FoodId == gi.FoodId && i.FoodVariantId == gi.FoodVariantId);
                    if (existing != null)
                    {
                        // Keep the signed-in selection when customizations differ.
                        var sameExtras = existing.Extras.OrderBy(e => e.FoodAddonId).Select(e => (e.FoodAddonId, e.Quantity))
                            .SequenceEqual(gi.Extras.OrderBy(e => e.FoodAddonId).Select(e => (e.FoodAddonId, e.Quantity)));
                        if (sameExtras)
                        {
                            existing.Quantity = checked(existing.Quantity + gi.Quantity);
                            // Matching selections also contribute their independently selected extras.
                            var guestExtras = gi.Extras.ToDictionary(extra => extra.FoodAddonId);
                            foreach (var extra in existing.Extras)
                                extra.Quantity = checked(extra.Quantity + guestExtras[extra.FoodAddonId].Quantity);
                        }
                    }
                    else
                    {
                        userCart.Items.Add(new CartItem
                        {
                            FoodId = gi.FoodId,
                            FoodVariantId = gi.FoodVariantId,
                            Quantity = gi.Quantity,
                            Extras = gi.Extras.Select(e => new CartItemExtra { FoodAddonId = e.FoodAddonId, Quantity = e.Quantity }).ToList()
                        });
                    }
                }
                userCart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Cart.RemoveCartAsync(guestCart, ct);
                await _unitOfWork.Cart.SaveChangesAsync(ct);
                return await MapAsync(userCart);
            }

            // Different restaurants: keep the user's own cart, drop the guest one.
            await _unitOfWork.Cart.RemoveCartAsync(guestCart, ct);
            await _unitOfWork.Cart.SaveChangesAsync(ct);
            return await MapAsync(userCart);
        }
    }
}