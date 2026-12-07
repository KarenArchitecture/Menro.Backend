// Menro.Application/Common/Media/MediaStorageOptions.cs
namespace Menro.Application.Common.Media
{
    public class MediaStorageOptions
    {
        public string RootPath { get; set; } = string.Empty;

        // Optional public origin. When empty, the provider uses the current request origin.
        public string BaseUrl { get; set; } = string.Empty;
    }
}
