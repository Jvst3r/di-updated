using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing
{
    public class WordPreProcessor : IWordPreProcessor
    {
        private readonly string[] executingWords;

        public WordPreProcessor(string[] wordsToExecute)
        {
            executingWords = wordsToExecute;
        }

        public IEnumerable<string> ProcessWords(IEnumerable<string> words) =>
                                                            ExecuteWords(words)
                                                            .Select(x => x.ToLower())
                                                            .ToList();

        private List<string> ExecuteWords(IEnumerable<string> words)
        {
            throw new NotImplementedException();
        }
    }
}
