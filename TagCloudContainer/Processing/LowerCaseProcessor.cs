using TagCloudContainer.Interfaces;

public class LowerCaseWordProcessor : IWordProcessor
{
    public string ProcessWord(string word)
    {
        return word.ToLowerInvariant();
    }
}