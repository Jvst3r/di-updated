using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IWordProcessor
    {
        IEnumerable<string> Process(IEnumerable<string> words);

    }
}
