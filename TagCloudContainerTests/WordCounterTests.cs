using System;
using TagCloudContainer.Models;
using FluentAssertions;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordCounterTests
    {
        private WordCounter counter;
        [SetUp]
        public void Setup()
        {
            counter = new WordCounter();
        }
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
            var words = new List<string>();

            var result = counter.CountWords(words);

            result.Should().BeEmpty();
        }

        [Test]
        public void CountWords_ReturnsOne_WhenWordOccursOnce()
        {
            var words = new List<string> { "кот" };

            var result = counter.CountWords(words);

            result.Should().ContainKey("кот").Should().Be(1);
        }
    }
}
