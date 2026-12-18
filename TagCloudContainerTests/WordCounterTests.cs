using FluentAssertions;
using TagCloudContainer.Models;
using TagCloudContainer.Services;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordCounterTests
    {
        private readonly WordCounter counter = new();

        [Test]
        public void CountWords_ReturnsCorrectWordFrequencies()
        {
            var words = new List<string>
            {
                "кот",
                "собака",
                "кот",
                "дерево",
                "кот",
                "собака"
            };

            var result = counter.CountWords(words);

            result.Should()
            .BeEquivalentTo
            (
                new Dictionary<string, int>
                {
                    { "кот", 3 },
                    { "собака", 2 },
                    { "дерево", 1 }
                }
            );
        }

        [Test]
        public void CountWords_ReturnsEmptyDictionary_WhenListIsEmpty()
        {
            var result = counter.CountWords(Array.Empty<string>());

            result.Should().BeEmpty();
        }

        [Test]
        public void CountWords_ReturnsOne_WhenWordOccursOnce()
        {
            var result = counter.CountWords(new[] { "кот" });

            result.Should().ContainSingle()
                .Which.Should().Be(new WordData("кот", 1));
        }
    }
}
