using Menro.Domain.Entities;

namespace Menro.Application.Features.Foods.Helpers;

public static class FoodSelection
{
    public static FoodVariant? ResolveVariant(Food food, int? variantId)
    {
        var variants = food.Variants.Where(v => !v.IsDeleted).ToList();
        if (variants.Count == 0)
        {
            if (variantId.HasValue) throw new InvalidOperationException("نوع انتخاب‌شده دیگر موجود نیست.");
            return null;
        }
        var variant = variantId.HasValue
            ? variants.FirstOrDefault(v => v.Id == variantId && v.IsAvailable)
            : variants.Where(v => v.IsAvailable).OrderByDescending(v => v.IsDefault == true).ThenBy(v => v.Id).FirstOrDefault();
        return variant ?? throw new InvalidOperationException("نوع غذا در حال حاضر موجود نیست.");
    }

    public static List<FoodAddon> AvailableAddons(Food food, FoodVariant? variant) =>
        (variant == null ? food.Addons : variant.Addons).Where(a => !a.IsDeleted).ToList();

    public static FoodAddon RequireAddon(IEnumerable<FoodAddon> addons, int id) =>
        addons.FirstOrDefault(a => a.Id == id) ?? throw new InvalidOperationException("مخلفات انتخاب‌شده دیگر برای این غذا موجود نیست. سبد را اصلاح کنید.");

    public static int LineTotal(int foodUnitPrice, int foodQuantity, IEnumerable<(int UnitPrice, int Quantity)> extras)
    {
        checked
        {
            if (foodUnitPrice < 0) throw new InvalidOperationException("قیمت غذا معتبر نیست.");
            var total = foodUnitPrice * foodQuantity;
            foreach (var (unitPrice, quantity) in extras)
            {
                if (quantity <= 0 || unitPrice < 0) throw new InvalidOperationException("قیمت یا تعداد مخلفات معتبر نیست.");
                total += unitPrice * quantity;
            }
            return total;
        }
    }

    public static int UnitPrice(Food food, FoodVariant? variant, IEnumerable<(FoodAddon Addon, int Quantity)> extras)
    {
        checked
        {
            var total = variant?.Price ?? food.Price;
            if (total < 0) throw new InvalidOperationException("قیمت غذا معتبر نیست.");
            foreach (var (addon, quantity) in extras)
            {
                if (quantity <= 0 || addon.ExtraPrice < 0) throw new InvalidOperationException("قیمت یا تعداد مخلفات معتبر نیست.");
                total += addon.ExtraPrice * quantity;
            }
            return total;
        }
    }
}
