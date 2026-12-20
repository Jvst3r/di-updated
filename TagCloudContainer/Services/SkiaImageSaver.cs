using SkiaSharp;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Services
{
    public class SkiaImageSaver(
        SKEncodedImageFormat format,
        int quality) : IImageSaver
    {
        public void Save(SKBitmap bitmap, string path)
        {
            using var image = SKImage.FromBitmap(bitmap);

            using var data = image.Encode(format, quality)
                ?? throw new InvalidOperationException(
                    "Не удалось создать PNG");

            using var stream = File.Create(path);

            data.SaveTo(stream);
        }
    }
}
