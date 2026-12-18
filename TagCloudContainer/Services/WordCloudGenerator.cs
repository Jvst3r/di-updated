using TagCloudContainer.Configurations;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services
{
    internal class WordCloudGenerator
    {
        public double CalculateFontSize(WordData word,
        WordCloudSettings settings)
        {
            var relativeSize = word.RelativeSize
                ?? throw new InvalidOperationException("Размеры не посчитаы");//

            return settings.MinFontSize + relativeSize *
                   (settings.MaxFontSize - settings.MinFontSize);
        }
    }
}
