using SkiaSharp;
using TronderLeikan.Application.Common.Interfaces;

namespace TronderLeikan.Infrastructure.Services;

// Konverterer og skalerer bilder med SkiaSharp. Application vet ikke om SkiaSharp
internal sealed class SkiaImageProcessor : IImageProcessor
{
    private const int WebpQuality = 85;

    // Profilbilder: 256x256 px, WebP
    public Task<byte[]> ProcessPersonImageAsync(Stream input, CancellationToken ct) =>
        Task.FromResult(CropResizeToWebp(input, 256, 256));

    // Spillbannere: 1200x400 px, WebP
    public Task<byte[]> ProcessGameBannerAsync(Stream input, CancellationToken ct) =>
        Task.FromResult(CropResizeToWebp(input, 1200, 400));

    // Beskjærer midten til målformatet før skalering, så bildet ikke strekkes
    private static byte[] CropResizeToWebp(Stream input, int width, int height)
    {
        using var source = SKBitmap.Decode(input)
            ?? throw new InvalidDataException("Fila er ikke et bilde som kan leses.");

        var scale = Math.Max((float)width / source.Width, (float)height / source.Height);
        var cropWidth = width / scale;
        var cropHeight = height / scale;
        var crop = SKRect.Create(
            (source.Width - cropWidth) / 2,
            (source.Height - cropHeight) / 2,
            cropWidth,
            cropHeight);

        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        using var image = SKImage.FromBitmap(source);
        surface.Canvas.DrawImage(
            image,
            crop,
            SKRect.Create(width, height),
            new SKSamplingOptions(SKCubicResampler.Mitchell));

        using var result = surface.Snapshot();
        using var data = result.Encode(SKEncodedImageFormat.Webp, WebpQuality);
        return data.ToArray();
    }
}
