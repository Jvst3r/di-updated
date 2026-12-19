using SkiaSharp;
using TagCloudContainer.Configurations;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services
{
    public class SingleColorProvider : IWordColorProvider
    {
        public SKColor GetColor(WordData word, WordCloudSettings settings)
        {
            return SKColor.Parse(settings.TextColor);
        }
    }
}
