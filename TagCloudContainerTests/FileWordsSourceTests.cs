using FluentAssertions;
using TagCloudContainer.Sources;
namespace TagCloudContainerTests
{
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class FileWordsSourceTests
    {
        private readonly string path = Path.GetTempFileName();
        private readonly FileWordsSource source = new();


        [Test]
        public void ReadWords_ReturnsWordsFromFile()
        {
            File.WriteAllLines(path, new[] { "кот", "собака", "дерево" });

            var result = source.ReadFile(path);

            result.Should().BeEqualTo(new List<string>() { "кот", "собака", "дерево" });
        }

        [Test]
        public void ReadWords_ReturnsEmptyCollection_WhenFileIsEmpty()
        {
            var result = source.ReadFile(path);

            result.Should().BeEmpty();
        }
        
        [TearDown]
        public void DeleteTestFile()
        {
            File.Delete(path);
        }
    }
}
