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
        Assert.Equal(addons ? 230 : 200, response.Cart!.Total);
        Assert.Equal(variant?.Id, Assert.Single(response.Cart.Items).VariantId);
        Assert.NotNull(savedCart);
        carts.GetActiveCartAsync("customer", null, Arg.Any<CancellationToken>()).Returns(savedCart);
        Order? savedOrder = null;
        orders.AddOrderAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>()).Returns(call => { savedOrder = call.Arg<Order>(); return Task.CompletedTask; });
        var checkout = new OrderCreationService(uow, Substitute.For<IFoodService>(), identity, Substitute.For<INotificationService>());
        var result = await checkout.CheckoutFromCartAsync(new CheckoutRequestDto());
        Assert.Equal(response.Cart.Total, result.TotalPrice);
        var line = Assert.Single(savedOrder!.OrderItems);
        Assert.Equal("Pizza", line.FoodTitleSnapshot); Assert.Equal(variant?.Name, line.VariantTitleSnapshot); Assert.Equal(variant?.Id, line.FoodVariantId);
        if (addons) { var extra = Assert.Single(line.Extras); Assert.Equal("Sauce", extra.AddonTitleSnapshot); Assert.Equal(3, extra.Quantity); Assert.Equal(5, extra.ExtraPrice); }
        else Assert.Empty(line.Extras);
        await orders.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await carts.Received(1).RemoveCartAsync(savedCart!, Arg.Any<CancellationToken>());
    }
}
