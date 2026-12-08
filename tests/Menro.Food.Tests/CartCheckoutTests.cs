using Menro.Application.Common.Interfaces;
using Menro.Application.Features.Cart.DTOs;
using Menro.Application.Features.Cart.Services.Implementations;
using Menro.Application.Features.Foods.Services.Interfaces;
using Menro.Application.Features.Orders.DTOs;
using Menro.Application.Features.Orders.Services.Implementations;
using Menro.Domain.Entities;
using Menro.Domain.Interfaces;
using NSubstitute;
using Xunit;

namespace Menro.Food.Tests;
public class CartCheckoutTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task AddAndCheckoutPreservesSelectionAndSnapshots(bool variantMode, bool addons)
    {
        var uow = Substitute.For<IUnitOfWork>();
        var foods = Substitute.For<IFoodRepository>(); var carts = Substitute.For<ICartRepository>(); var orders = Substitute.For<IOrderRepository>();
        uow.Food.Returns(foods); uow.Cart.Returns(carts); uow.Order.Returns(orders);
        var identity = Substitute.For<ICartIdentityAccessor>(); identity.UserId.Returns("customer");
        var food = new Domain.Entities.Food { Id = 1, RestaurantId = 3, Name = "Pizza", Price = variantMode ? 0 : 100 };
        FoodVariant? variant = variantMode ? new() { Id = 10, FoodId = 1, Name = "Large", Price = 100, IsDefault = true } : null;
        if (variant != null) food.Variants.Add(variant);
        if (addons) (variant?.Addons ?? food.Addons).Add(new() { Id = 20, Name = "Sauce", ExtraPrice = 5 });
        foods.GetFoodWithVariantsAsync(1).Returns(food);
        Cart? savedCart = null;
        carts.AddCartAsync(Arg.Any<Cart>(), Arg.Any<CancellationToken>()).Returns(call => { savedCart = call.Arg<Cart>(); savedCart.Restaurant = new Restaurant { Id = 3, Name = "Restaurant" }; return Task.CompletedTask; });
        var service = new CartService(uow, identity, Substitute.For<IMediaStorageProvider>());
        var response = await service.SetItemAsync(new SetCartItemRequestDto { FoodId = 1, VariantId = variant?.Id, Quantity = 2, Addons = addons ? new() { new() { FoodAddonId = 20, Quantity = 3 } } : new() });
        Assert.Equal(addons ? 215 : 200, response.Cart!.Total);
        Assert.Equal(variant?.Id, Assert.Single(response.Cart.Items).VariantId);
        Assert.NotNull(savedCart);
        carts.GetActiveCartAsync("customer", null, Arg.Any<CancellationToken>()).Returns(savedCart);
        var increased = await service.SetItemAsync(new SetCartItemRequestDto
        {
            FoodId = 1,
            VariantId = variant?.Id,
            Quantity = 3,
            Addons = addons ? new() { new() { FoodAddonId = 20, Quantity = 3 } } : new()
        });
        var increasedLine = Assert.Single(increased.Cart!.Items);
        Assert.Equal(100, increasedLine.UnitPrice);
        Assert.Equal(addons ? 315 : 300, increased.Cart.Total);
        if (addons) Assert.Equal(3, Assert.Single(increasedLine.Addons).Quantity);

        if (addons)
        {
            var edited = await service.SetItemAsync(new SetCartItemRequestDto
            {
                FoodId = 1,
                VariantId = variant?.Id,
                Quantity = 3,
                Addons = new() { new() { FoodAddonId = 20, Quantity = 4 } }
            });
            Assert.Equal(320, edited.Cart!.Total);
            Assert.Equal(3, Assert.Single(edited.Cart.Items).Quantity);
        }

        Order? savedOrder = null;
        orders.AddOrderAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>()).Returns(call => { savedOrder = call.Arg<Order>(); return Task.CompletedTask; });
        var checkout = new OrderCreationService(uow, Substitute.For<IFoodService>(), identity, Substitute.For<INotificationService>());
        var result = await checkout.CheckoutFromCartAsync(new CheckoutRequestDto());
        Assert.Equal(addons ? 320 : 300, result.TotalPrice);
        Assert.Equal(result.TotalPrice, Assert.Single(result.Items).LineTotal);
        var line = Assert.Single(savedOrder!.OrderItems);
        Assert.Equal("Pizza", line.FoodTitleSnapshot); Assert.Equal(variant?.Name, line.VariantTitleSnapshot); Assert.Equal(variant?.Id, line.FoodVariantId);
        Assert.Equal(3, line.Quantity);
        Assert.Equal(100, line.UnitPrice);
        Assert.Equal(result.TotalPrice, line.LineTotalSnapshot);
        Assert.Equal(result.TotalPrice, line.GetLineTotal());
        if (addons)
        {
            var extra = Assert.Single(line.Extras);
            Assert.Equal("Sauce", extra.AddonTitleSnapshot);
            Assert.Equal(4, extra.Quantity);
            Assert.Equal(5, extra.ExtraPrice);
        }
        else Assert.Empty(line.Extras);
        await orders.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await carts.Received(1).RemoveCartAsync(savedCart!, Arg.Any<CancellationToken>());
    }

    [Fact]
    public void LegacyOrderUsesTheOriginalUnitPrice()
    {
        var line = new OrderItem { UnitPrice = 115, Quantity = 2 };
        line.Extras.Add(new OrderItemExtra { ExtraPrice = 5, Quantity = 3 });

        Assert.Equal(230, line.GetLineTotal());
    }

}
