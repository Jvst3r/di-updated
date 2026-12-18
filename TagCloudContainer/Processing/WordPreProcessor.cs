using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing
{
    public class WordPreProcessor(IEnumerable<IWordProcessor> wordProcessors) : IWordPreProcessor
    {
        private readonly IEnumerable<IWordProcessor> wordProcessors;    
        public IEnumerable<string> ProcessWords(
            IEnumerable<string> words) =>
                                        words.Select(word =>
                                        wordProcessors.Aggregate(word,
                                            (current, processor) =>
                                                processor.ProcessWord(current)));

        private List<string> ExecuteWords(IEnumerable<string> words)
        {
            throw new NotImplementedException();
        }
    }
}
