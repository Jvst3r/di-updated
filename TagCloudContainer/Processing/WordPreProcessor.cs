using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing
{
    public class WordPreProcessor(IEnumerable<IWordProcessor> wordProcessors) : IWordPreProcessor
    {
        public IEnumerable<string> ProcessWords(IEnumerable<string> words)
        {
            return wordProcessors.Aggregate(words,
                            (current, processor) =>
                         processor.Process(current));
        }
    }
}
