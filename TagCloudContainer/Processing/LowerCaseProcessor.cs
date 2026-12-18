using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing;

public class LowerCaseWordProcessor : IWordProcessor
{
    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        return words.Select(word => word.ToLowerInvariant());
    }
}