using Menro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Menro.Infrastructure.Data.Seed;
using Menro.Infrastructure.Data.Seed.Contracts;

// NOTE: adjust this namespace to the folder where your other non-demo seeders live
// (SiteLink / GlobalFoodCategory seeders).
namespace Menro.Infrastructure.Data.Seed.Core.Seeders;
/// <summary>
/// Seeds the built-in restaurant themes. Idempotent per theme name: missing themes are
/// inserted, existing ones are never overwritten (so edits made by the system admin survive).
/// </summary>
public class ThemeSeeder : IDataSeeder
{
    private readonly MenroDbContext _db;

    public ThemeSeeder(MenroDbContext db)
    {
        _db = db;
    }

    public int Order => SeedOrder.Theme;

    public async Task SeedAsync()
    {
        var themes = new[]
        {
            Make(
                name: "مدرن", description: "تیره و مینیمال با تاکید نارنجی (ظاهر پیش‌فرض)", sortOrder: 1,
                bg: "#0C0F14", barBg: "#0C0F14", surface: "#1E232A",
                cardStart: "#262B33", cardEnd: "#161B20",
                text: "#FAFAF4", textMuted: "#A5ADC0", border: "#FAFAF410",
                primary: "#FF683C", onPrimary: "#FAFAF4",
                heroBtnStart: "#262B33", heroBtnEnd: "#161B20",
                searchBg: "#0C0F14", searchText: "#A5ADC0", searchBorder: "#00000000"),
            Make(
                name: "آبی روشن", description: "پس‌زمینه روشن با آبی (از طرح کارفرما)", sortOrder: 2,
                bg: "#EEF3FF", barBg: "#F8FAFF", surface: "#FFFFFF",
                cardStart: "#D6E2EE", cardEnd: "#C5D5E4",
                text: "#1B2433", textMuted: "#5D6B82", border: "#D5DEEE",
                primary: "#4F86F0", onPrimary: "#FFFFFF",
                heroBtnStart: "#36C0D6", heroBtnEnd: "#4F86F0",
                searchBg: "#FFFFFF", searchText: "#5D6B82", searchBorder: "#4F86F0"),
            Make(
                name: "سنتی", description: "قهوه‌ای گرم با طلایی و فیروزه‌ای ایرانی", sortOrder: 3,
                bg: "#2A140E", barBg: "#2A140E", surface: "#3A1D14",
                cardStart: "#47251A", cardEnd: "#3A1D14",
                text: "#F6E7CF", textMuted: "#C9A98A", border: "#5C3526",
                primary: "#C9962F", onPrimary: "#2A140E",
                heroBtnStart: "#C9962F", heroBtnEnd: "#9D7525",
                searchBg: "#3A1D14", searchText: "#C9A98A", searchBorder: "#5C3526"),
            Make(
                name: "غذاهای دریایی", description: "آبی عمیق اقیانوس با رنگ مرجانی", sortOrder: 4,
                bg: "#0B1F2E", barBg: "#0B1F2E", surface: "#12324A",
                cardStart: "#184058", cardEnd: "#12324A",
                text: "#EAF6FB", textMuted: "#9CC3D6", border: "#1F5170",
                primary: "#2EC4B6", onPrimary: "#06222A",
                heroBtnStart: "#2EC4B6", heroBtnEnd: "#24998E",
                searchBg: "#12324A", searchText: "#9CC3D6", searchBorder: "#1F5170"),
            Make(
                name: "فست فود", description: "روشن و پرانرژی با قرمز و زرد، دکمه‌های گرد", sortOrder: 5,
                bg: "#FFF4D6", barBg: "#FFFFFF", surface: "#FFFFFF",
                cardStart: "#FFFFFF", cardEnd: "#FFE9B0",
                text: "#2B1408", textMuted: "#7A5A45", border: "#F2D28B",
                primary: "#E5251B", onPrimary: "#FFFFFF",
                heroBtnStart: "#E5251B", heroBtnEnd: "#B31D15",
                searchBg: "#FFFFFF", searchText: "#7A5A45", searchBorder: "#E5251B"),
            Make(
                name: "ساحلی", description: "شنی و روشن با فیروزه‌ای دریا و نارنجی غروب", sortOrder: 6,
                bg: "#FDF3E1", barBg: "#FFFFFF", surface: "#FFFFFF",
                cardStart: "#FFFFFF", cardEnd: "#FBE6C4",
                text: "#1C3B4A", textMuted: "#5F7D8A", border: "#EFD9B4",
                primary: "#087F90", onPrimary: "#FFFFFF",
                heroBtnStart: "#087F90", heroBtnEnd: "#066370",
                searchBg: "#FFFFFF", searchText: "#5F7D8A", searchBorder: "#087F90"),
            Make(
                name: "ایتالیایی", description: "کرم گرم با قرمز گوجه و سبز ریحان", sortOrder: 7,
                bg: "#F6F0E4", barBg: "#FFFDF8", surface: "#FFFDF8",
                cardStart: "#FFFDF8", cardEnd: "#EFE6D2",
                text: "#2A2A22", textMuted: "#6E6A5A", border: "#DDD2B8",
                primary: "#B8231F", onPrimary: "#FFFFFF",
                heroBtnStart: "#B8231F", heroBtnEnd: "#901B18",
                searchBg: "#FFFDF8", searchText: "#6E6A5A", searchBorder: "#B8231F"),
            Make(
                name: "چینی / آسیایی", description: "قرمز لاکی و طلایی روی زمینه تیره", sortOrder: 8,
                bg: "#160D0D", barBg: "#160D0D", surface: "#241414",
                cardStart: "#301A1A", cardEnd: "#241414",
                text: "#F7EBE0", textMuted: "#C4A89A", border: "#4A2626",
                primary: "#D62828", onPrimary: "#FFFFFF",
                heroBtnStart: "#D62828", heroBtnEnd: "#A71F1F",
                searchBg: "#241414", searchText: "#C4A89A", searchBorder: "#4A2626"),
            Make(
                name: "کافه", description: "روشن و آرام با قهوه‌ای لاته", sortOrder: 9,
                bg: "#EFE6DC", barBg: "#FBF7F2", surface: "#FBF7F2",
                cardStart: "#FBF7F2", cardEnd: "#E3D5C6",
                text: "#3B2A20", textMuted: "#7D6757", border: "#D6C4B2",
                primary: "#6F4A34", onPrimary: "#FFFFFF",
                heroBtnStart: "#6F4A34", heroBtnEnd: "#573A29",
                searchBg: "#FBF7F2", searchText: "#7D6757", searchBorder: "#6F4A34"),
            Make(
                name: "باغ رستوران", description: "سبز جنگلی با لهجه‌ی زرد", sortOrder: 10,
                bg: "#0F2416", barBg: "#0F2416", surface: "#17331F",
                cardStart: "#1E3F28", cardEnd: "#17331F",
                text: "#ECF6E9", textMuted: "#9FC4A3", border: "#2A5436",
                primary: "#8BC34A", onPrimary: "#0F2416",
                heroBtnStart: "#8BC34A", heroBtnEnd: "#6C983A",
                searchBg: "#17331F", searchText: "#9FC4A3", searchBorder: "#2A5436"),
            Make(
                name: "شیرینی و بستنی", description: "صورتی ملایم با بنفش، گوشه‌های کاملا گرد", sortOrder: 11,
                bg: "#FFF0F5", barBg: "#FFFFFF", surface: "#FFFFFF",
                cardStart: "#FFFFFF", cardEnd: "#FFE0EC",
                text: "#4A1D33", textMuted: "#8F5A74", border: "#F6C9DB",
                primary: "#D6336C", onPrimary: "#FFFFFF",
                heroBtnStart: "#D6336C", heroBtnEnd: "#A72854",
                searchBg: "#FFFFFF", searchText: "#8F5A74", searchBorder: "#D6336C")
        };

        var existingNames = await _db.RestaurantThemes
            .Select(t => t.Name)
            .ToListAsync();

        var toAdd = themes
            .Where(t => !existingNames.Contains(t.Name))
            .ToList();

        if (toAdd.Count == 0)
        {
            Console.WriteLine("[Seed] Restaurant themes already seeded.");
            return;
        }

        await _db.RestaurantThemes.AddRangeAsync(toAdd);
        await _db.SaveChangesAsync();

        Console.WriteLine($"[Seed] {toAdd.Count} restaurant themes seeded.");
    }

    // Named arguments only: 15 colors in a row are easy to mix up positionally.
    private static RestaurantTheme Make(
        string name, string description, int sortOrder,
        string bg, string barBg, string surface, string cardStart, string cardEnd,
        string text, string textMuted, string border,
        string primary, string onPrimary,
        string heroBtnStart, string heroBtnEnd,
        string searchBg, string searchText, string searchBorder) => new()
    {
        Name = name,
        Description = description,
        SortOrder = sortOrder,
        IsActive = true,
        BgColor = bg,
        BarBgColor = barBg,
        SurfaceColor = surface,
        CardStartColor = cardStart,
        CardEndColor = cardEnd,
        TextColor = text,
        TextMutedColor = textMuted,
        BorderColor = border,
        PrimaryColor = primary,
        OnPrimaryColor = onPrimary,
        HeroBtnStartColor = heroBtnStart,
        HeroBtnEndColor = heroBtnEnd,
        SearchBgColor = searchBg,
        SearchTextColor = searchText,
        SearchBorderColor = searchBorder
    };
}
