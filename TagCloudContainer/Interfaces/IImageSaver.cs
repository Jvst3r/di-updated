using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IImageSaver
    {
        void Save(SKBitmap bitmap, string path);
    }
}
