using SkiaSharp;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Services
{
    public class PngImageSaver : IImageSaver
    {
        public void Save(SKBitmap bitmap, string path)
        {
            using var image = SKImage.FromBitmap(bitmap);

            using var data = image.Encode(SKEncodedImageFormat.Png, 100)
                ?? throw new InvalidOperationException(
                    "Не удалось создать PNG");

            using var stream = File.Create(path);

            data.SaveTo(stream);
        }
    }
}
