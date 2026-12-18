using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IWordCounter
    {
        public IDictionary<string, int> CountWords(IEnumerable<string> words);
    }
}
