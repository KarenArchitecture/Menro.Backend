using System.ComponentModel.DataAnnotations;

namespace Menro.Domain.Entities
{
    public class RestaurantFont
    {
        [Key]
        public int Id { get; set; }

        // Display name shown in the picker
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // CSS family name used in @font-face (must be unique)
        [Required, MaxLength(60)]
        public string FontFamily { get; set; } = string.Empty;

        // Stored file name (.woff2 / .woff); resolved to a URL through IMediaStorageProvider
        [Required, MaxLength(200)]
        public string FileName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
    }
}