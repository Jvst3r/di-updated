using TagCloudContainer.Interfaces;

namespace TagCloudContainer.Processing
{

    public class TrimWordProcessor : IWordProcessor
    {
        public IEnumerable<string> Process(IEnumerable<string> words) => words
                .Select(word => word.Trim())
                .Where(word => word.Length > 0);
        
    }
}