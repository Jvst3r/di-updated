using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing;

public class StopWordProcessor(IEnumerable<string> stopWords) : IWordProcessor
{
    private readonly HashSet<string>excludedWords = stopWords
            .Select(word => word.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words.Where(word => !excludedWords.Contains(word));
    }
}