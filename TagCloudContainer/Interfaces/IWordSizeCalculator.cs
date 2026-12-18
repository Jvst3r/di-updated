using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Models;

namespace TagCloudContainer.Interfaces
{
    public interface IWordSizeCalculator
    {
        public IEnumerable<WordData> CalculateSizes(IEnumerable<WordData> words);
    }
}
