using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagCloudContainer.Interfaces
{
    public interface IFileWordsSource 
    {
        public List<String> ReadFile(string file);
    }
}
