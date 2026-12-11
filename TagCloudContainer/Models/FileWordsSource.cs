using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Models
{
    public class FileWordsSource : IFileWordsSource
    {
        public FileWordsSource() { }

        public List<string> ReadFile(string file)
        {
            throw new NotImplementedException();
        }
    }
}
