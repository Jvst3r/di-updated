using TagCloudContainer.DTO;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services;

public class WordCloudDataPreparer(
        IFileWordsSource wordSource,
        IWordPreProcessor wordPreProcessor,
        IWordCounter wordCounter,
        IWordSizeCalculator wordSizeCalculator)
{
    public WordCloudData Prepare(string filePath)
    {
        var words = wordSource.ReadFile(filePath);
        var processedWords = wordPreProcessor.ProcessWords(words);
        var frequencies = wordCounter.CountWords(processedWords);
        var sizes = wordSizeCalculator.CalculateSizes(frequencies);

        return new WordCloudData(sizes.ToArray());
    }
}