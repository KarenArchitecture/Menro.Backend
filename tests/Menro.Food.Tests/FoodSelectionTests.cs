using Menro.Application.Features.Foods.Helpers;
using Menro.Domain.Entities;
using Menro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Menro.Food.Tests;
public class FoodSelectionTests
{
    [Theory]
    [InlineData(false, false, 80000, 3, 240000)]
    [InlineData(false, true, 150000, 2, 330000)]
    [InlineData(true, true, 200000, 2, 430000)]
    public void PricesAllThreeProductModes(bool hasVariants, bool hasAddons, int price, int count, int total)
    {
        var food = new Domain.Entities.Food { Id = 1, Price = hasVariants ? 0 : price };
        if (hasVariants) food.Variants.Add(new FoodVariant { Id = 10, FoodId = 1, Price = price, IsDefault = true });
        var variant = FoodSelection.ResolveVariant(food, hasVariants ? 10 : null);
        if (hasAddons) (variant == null ? food.Addons : variant.Addons).Add(new FoodAddon { Id = 20, ExtraPrice = 5000 });
        var extras = FoodSelection.AvailableAddons(food, variant).Select(a => (a, 3));
        Assert.Equal(total, FoodSelection.UnitPrice(food, variant, extras) * count);
        Assert.Equal(hasVariants, variant != null);
    }

    [Fact] public void UnavailableVariantsNeverFallBackToFoodPrice()
    {
        var food = new Domain.Entities.Food { Price = 0, Variants = new List<FoodVariant> { new() { Id = 2, IsAvailable = false } } };
        Assert.Throws<InvalidOperationException>(() => FoodSelection.ResolveVariant(food, null));
    }
    [Fact] public void RejectsForeignVariant() => Assert.Throws<InvalidOperationException>(() => FoodSelection.ResolveVariant(new(), 99));
    [Fact] public void RejectsForeignAddon() => Assert.Throws<InvalidOperationException>(() => FoodSelection.RequireAddon(new List<FoodAddon>(), 99));
    [Fact] public void DetectsPriceOverflow() => Assert.Throws<OverflowException>(() => FoodSelection.UnitPrice(new() { Price = int.MaxValue }, null, new[] { (new FoodAddon { ExtraPrice = 1 }, 1) }));
    [Fact] public void RejectsNegativeAddonQuantity() => Assert.Throws<InvalidOperationException>(() => FoodSelection.UnitPrice(new(), null, new[] { (new FoodAddon { ExtraPrice = 1 }, -1) }));
    [Fact] public void VariantSelectionCannotUseFoodLevelAddons()
    {
        var food = new Domain.Entities.Food { Addons = new List<FoodAddon> { new() { Id = 1 } } };
        Assert.Empty(FoodSelection.AvailableAddons(food, new FoodVariant()));
    }
    [Fact] public void ModelSupportsNullableVariantAndFoodAddonOwner()
    {
        using var db = new MenroDbContext(new DbContextOptionsBuilder<MenroDbContext>().UseSqlServer("Server=localhost;Database=ModelOnly;Integrated Security=true").Options);
        Assert.True(db.Model.FindEntityType(typeof(CartItem))!.FindProperty(nameof(CartItem.FoodVariantId))!.IsNullable);
        Assert.True(db.Model.FindEntityType(typeof(FoodAddon))!.FindProperty(nameof(FoodAddon.FoodVariantId))!.IsNullable);
        Assert.True(db.Model.FindEntityType(typeof(FoodAddon))!.FindProperty(nameof(FoodAddon.FoodId))!.IsNullable);
        Assert.Null(db.Model.FindEntityType(typeof(OrderItem))!.GetQueryFilter());
        Assert.Null(db.Model.FindEntityType(typeof(OrderItemExtra))!.GetQueryFilter());
    }
}
