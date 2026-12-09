using SkiaSharp;
using Xunit;

namespace Menro.Food.Tests;

public class MediaCodecTests
{
    [Fact]
    public void NativeCodecCanEncodeAndDecodeWebp()
    {
        using var bitmap = new SKBitmap(8, 4);
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Webp, 80);
        using var decoded = SKBitmap.Decode(encoded);
        Assert.Equal((8, 4), (decoded.Width, decoded.Height));
    }
}
