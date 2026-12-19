using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Configurations;
using TagCloudContainer.Models;

namespace TagCloudContainer.Interfaces
{
    public interface IWordColorProvider
    {
        SKColor GetColor(WordData word, WordCloudSettings settings);
    }
}
