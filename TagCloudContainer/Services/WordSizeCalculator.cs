using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services
{
    public class WordSizeCalculator : IWordSizeCalculator
    {
        public IEnumerable<WordData> CalculateSizes(IEnumerable<WordData> words)
        {
            var wordData = words.ToArray();

            var maxFrequency = wordData
                .Select(x => x.Frequency)
                .DefaultIfEmpty(1)
                .Max();

            return wordData.Select(x => x with
            {
                RelativeSize = (double)x.Frequency / maxFrequency
            });
        }
    }
}
