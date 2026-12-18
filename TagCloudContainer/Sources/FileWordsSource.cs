using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Sources
{
    public class FileWordsSource : IFileWordsSource
    {
        public FileWordsSource() { }

        public IEnumerable<string> ReadFile(string file)
        {
            return File.ReadLines(file);
        }
    }
}
