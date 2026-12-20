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
        public SKBitmap Generate(WordCloudData data, WordCloudSettings settings)
        {
            if (settings.Width <= 0 
                || settings.Height <= 0 
                || settings.MinFontSize <= 0
                || settings.MinFontSize >= settings.MaxFontSize)
                throw new ArgumentException("Некорректный холст");

           if (string.IsNullOrWhiteSpace(settings.FontFamily))
                    throw new ArgumentException("Не указано название шрифта");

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

                    var padding = 2;
                    var size = new Size(
                        (int)Math.Ceiling(bounds.Width) + 2 * padding,
                        (int)Math.Ceiling(bounds.Height) + 2 * padding);
                    var box = layouter.PutNextRectangle(size);

                    if (box.Left < 0 
                    || box.Top < 0 
                    || box.Right > settings.Width 
                    || box.Bottom > settings.Height)
                        throw new InvalidOperationException(
                            $"Слово «{word.Word}» выходит за границы, нужен холст больше или шрифт меньше");

                    canvas.DrawText(word.Word, box.Left + padding - bounds.Left,
                        box.Top + padding - bounds.Top, SKTextAlign.Left, font, paint);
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
    }
}
