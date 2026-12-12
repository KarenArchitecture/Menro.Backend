namespace Menro.Domain.Entities;

public class RestaurantAdImpression
{
    public int AdId { get; set; }
    public string AccountKey { get; set; } = string.Empty;
    public DateTime LastCountedUtc { get; set; }
}
