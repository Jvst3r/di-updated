using SkiaSharp;
using System.Drawing;
using TagCloudContainer.Configurations;
using TagCloudContainer.DTO;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;
using TagsCloudVisualization.Models.Interfaces;

namespace TagCloudContainer.Services
{
    public class WordCloudGenerator(
    Func<Point, ICircularCloudLayouter> createLayouter,
    IWordColorProvider colorProvider)
    {
        private const int Padding = 2;

        public SKBitmap Generate(WordCloudData data, WordCloudSettings settings)
        {
            ValidateSettings(settings);

            using var typeface = SKTypeface.FromFamilyName(settings.FontFamily);
            using var paint = new SKPaint { IsAntialias = true };
            var center = new Point(settings.Width / 2, settings.Height / 2);
            var layouter = createLayouter(center);
            var bitmap = new SKBitmap(settings.Width, settings.Height);

            try
            {
                using var canvas = new SKCanvas(bitmap);
                canvas.Clear(SKColor.Parse(settings.BackgroundColor));

                foreach (var word in data.Words.OrderByDescending(w => w.Frequency))
                {
                    using var font = new SKFont(typeface, (float)CalculateFontSize(word, settings));
                    paint.Color = colorProvider.GetColor(word, settings);

                    font.MeasureText(word.Word, out SKRect bounds, paint);

                    var size = CalculateWordSize(bounds);
                    var leangrect = layouter.PutNextRectangle(size); //тут у меня забагалась студия, я не могу переименовать переменную :))))))



                    EnsureWordFits(leangrect, settings, word.Word);

                    canvas.DrawText(word.Word, leangrect.Left + Padding - bounds.Left,
                        leangrect.Top + Padding - bounds.Top, SKTextAlign.Left, font, paint);
                }

                return bitmap;
            }

            catch
            {
                bitmap.Dispose();
                throw;
            }
        }


        public static double CalculateFontSize(WordData word,
            WordCloudSettings settings)
        {
            var relativeSize = word.RelativeSize
                ?? throw new InvalidOperationException("Размеры не посчитаы");//

            return settings.MinFontSize + relativeSize *
                   (settings.MaxFontSize - settings.MinFontSize);
        }

        private static void ValidateSettings(WordCloudSettings settings)
        {
            if (settings.Width <= 0 || settings.Height <= 0)
                throw new ArgumentException("Некорректные размеры изображения.");

            if (settings.MinFontSize <= 0 ||
                settings.MinFontSize >= settings.MaxFontSize)
                throw new ArgumentException("Некорректный диапазон размеров шрифта.");

            if (string.IsNullOrWhiteSpace(settings.FontFamily))
                throw new ArgumentException("Не указано название шрифта.");
        }

        private static Size CalculateWordSize(SKRect bounds) => new(
                (int)Math.Ceiling(bounds.Width) + Padding * 2,
                (int)Math.Ceiling(bounds.Height) + Padding * 2);

        private static void EnsureWordFits(Rectangle rectangle, 
            WordCloudSettings settings, string word)
        {
            if (rectangle.Left < 0
                   || rectangle.Top < 0
                   || rectangle.Right > settings.Width
                   || rectangle.Bottom > settings.Height)
                throw new InvalidOperationException(
                    $"Слово «{word}» выходит за границы, нужен холст больше или шрифт меньше");
        }
        
    }
}
