using FluentAssertions;
using TagCloudContainer.Sources;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class FileWordsSourceTests
    {
        private string path;
        private FileWordsSource source;
 
        
        [Test]
        public void ReadWords_ReturnsWordsFromFile()
        {
            source = new();
            path = CreateTempFile("кот", "собака", "дерево");

            var result = source.ReadFile(path);

            result.Should().BeEqualTo(new List<string>() { "кот", "собака", "дерево" });
        }

        [Test]
        public void ReadWords_ReturnsEmptyCollection_WhenFileIsEmpty()
        {
            source = new();
            var path = CreateTempFile();

            var result = source.ReadFile(path);
            File.Delete(path);

            result.Should().BeEmpty();
        }
        
        [TearDown]
        public void DeleteTestFile()
        {
            File.Delete(path);
        }

        private static string CreateTempFile(params string[] words)
        {
            var path = Path.Combine(Path.GetTempPath(),
                $"{Guid.NewGuid()}.txt");

            File.WriteAllLines(path, words);
            return path;
        }
    }
}
