using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services
{
    public class WordCounter : IWordCounter
    {
        public IEnumerable<WordData> CountWords(IEnumerable<string> words)
        {
            return words
            .GroupBy(word => word)
            .Select(group => new WordData(
                group.Key,
                group.Count()));
        }
    }
}
