using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing
{
    public class WordPreProcessor(IEnumerable<IWordProcessor> wordProcessors) : IWordPreProcessor
    {
        public IEnumerable<string> ProcessWords(
            IEnumerable<string> words) =>
                                        words.Select(word =>
                                        wordProcessors.Aggregate(word,
                                            (current, processor) =>
                                                processor.ProcessWord(current)));
    }
}
