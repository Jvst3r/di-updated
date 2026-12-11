using TagCloudContainer.DTO;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Models;

namespace TagCloudContainer.Services;

public class WordCloudDataPreparer
{
    private readonly IFileWordsSource wordSource;
    private readonly IWordPreProcessor wordPreProcessor;
    private readonly IWordCounter wordCounter;
    private readonly IWordSizeCalculator wordSizeCalculator;

    public WordCloudDataPreparer(
        FileWordsSource wordSource,
        IWordPreProcessor wordPreProcessor,
        IWordCounter wordCounter,
        IWordSizeCalculator wordSizeCalculator)
    {
        this.wordSource = wordSource;
        this.wordPreProcessor = wordPreProcessor;
        this.wordCounter = wordCounter;
        this.wordSizeCalculator = wordSizeCalculator;
    }

    public WordCloudData Prepare(string filePath)
    {
        var words = wordSource.ReadFile(filePath);
        var processedWords = wordPreProcessor.ProcessWords(words);
        var frequencies = wordCounter.CountWords(processedWords);
        var sizes = wordSizeCalculator.CalculateSizes(frequencies);


        return new WordCloudData(frequencies, sizes);
    }
}