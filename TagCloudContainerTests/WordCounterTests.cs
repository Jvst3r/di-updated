using System;
using FluentAssertions;
using TagCloudContainer.Services;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordCounterTests
    {
        private WordCounter counter;

        [Test]
        public void CountWords_ReturnsCorrectWordFrequencies()
        {
            counter = new WordCounter();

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

            result.Should().BeEquivalentTo(
                new Dictionary<string, int>
                {
                    { "кот", 3 },
                    { "собака", 2 },
                    { "дерево", 1 }
                });
        }

        [Test]
        public void CountWords_ReturnsEmptyDictionary_WhenListIsEmpty()
        {
            counter = new WordCounter();
            var words = new List<string>();

            var result = counter.CountWords(words);

            result.Should().BeEmpty();
        }

        [Test]
        public void CountWords_ReturnsOne_WhenWordOccursOnce()
        {
            counter = new WordCounter();
            var words = new List<string> { "кот" };

            var result = counter.CountWords(words);

            result.Should().ContainKey("кот").Should().Be(1);
        }
    }
}
