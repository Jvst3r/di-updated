using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IWordPreProcessor
    {
        public List<string> ProcessWords(List<string> wordsToExecute);
    }
}
