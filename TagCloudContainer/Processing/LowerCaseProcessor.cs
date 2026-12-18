using TagCloudContainer.Interfaces;
namespace TagCloudContainer.Processing
{ 
public class LowerCaseWordProcessor : IWordProcessor
{
    public string ProcessWord(string word)
    {
        return word.ToLowerInvariant();
    }
}
