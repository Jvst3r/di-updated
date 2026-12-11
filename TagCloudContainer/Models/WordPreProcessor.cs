using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Models
{
    public class WordPreProcessor : IWordPreProcessor
    {
        private readonly string[] executingWords;

        public WordPreProcessor(string[] wordsToExecute)
        {
            executingWords = wordsToExecute;
        }

        public List<string> ProcessWords(List<string> words) =>
                                                            ExecuteWords(words)
                                                            .Select(x => x.ToLower())
                                                            .ToList();

        private List<string> ExecuteWords(List<string> words)
        {
            throw new NotImplementedException();
        }
    }
}
