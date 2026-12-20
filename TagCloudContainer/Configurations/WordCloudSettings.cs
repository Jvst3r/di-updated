using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Configurations
{
    public record WordCloudSettings(
     int Width = 800,
     int Height = 600,
     int MinFontSize = 12,
     int MaxFontSize = 72,
     string FontFamily = "Arial",
     string BackgroundColor = "#FFFFFF",
     string TextColor = "#2563EB",
     string ImageFormat = "png");
}
