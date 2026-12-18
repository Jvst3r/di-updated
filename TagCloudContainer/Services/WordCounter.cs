using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Services
{
    public class WordCounter : IWordCounter
    {
        public Dictionary<string, int> CountWords(IEnumerable<string> words)
        {
            throw new NotImplementedException();
        }
    }
}
