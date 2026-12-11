using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IWordSizeCalculator
    {
        public Dictionary<string, int> CalculateSizes(Dictionary<string, int> words);
    }
}
