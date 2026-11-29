using AwesomeAssertions;
using SkiaSharp;
using TronderLeikan.Infrastructure.Services;

namespace TronderLeikan.Infrastructure.Tests.Services;

public sealed class SkiaImageProcessorTests
{
    private readonly SkiaImageProcessor _processor = new();

    [Fact]
    public async Task ProcessPersonImage_LiggendeBilde_GirKvadratiskWebp()
    {
        using var input = LagPng(600, 300);

        var result = await _processor.ProcessPersonImageAsync(input, CancellationToken.None);

        using var codec = SKCodec.Create(new MemoryStream(result));
        codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Webp);
        codec.Info.Width.Should().Be(256);
        codec.Info.Height.Should().Be(256);
    }

    [Fact]
    public async Task ProcessGameBanner_StaendeBilde_GirBannerWebp()
    {
        using var input = LagPng(300, 600);

        var result = await _processor.ProcessGameBannerAsync(input, CancellationToken.None);

        using var codec = SKCodec.Create(new MemoryStream(result));
        codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Webp);
        codec.Info.Width.Should().Be(1200);
        codec.Info.Height.Should().Be(400);
    }

    [Fact]
    public async Task ProcessPersonImage_IkkeEtBilde_Kaster()
    {
        using var input = new MemoryStream("ikke et bilde"u8.ToArray());

        var act = () => _processor.ProcessPersonImageAsync(input, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidDataException>();
    }

    // Lager et ensfarget PNG-bilde i minnet
    private static MemoryStream LagPng(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.SteelBlue);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return new MemoryStream(data.ToArray());
    }
}
