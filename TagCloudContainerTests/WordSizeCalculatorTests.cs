using FluentAssertions;
using TagCloudContainer.Models;
using TagCloudContainer.Services;

namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordSizeCalculatorTests
    {
        private readonly WordSizeCalculator calculator = new();

        [Test]
        public void CalculateSizes_MoreFrequentWordGetsLargerSize()
        {
            var words = new[]
            {
                new WordData("кот", 2),
                new WordData("собака", 10)
            };

            var result = calculator.CalculateSizes(words);

            result.Should().BeEquivalentTo
            (new[]
                {
                    new WordData("кот", 2, 0.2),
                    new WordData("собака", 10, 1.0)
                }
            );
        }

        [Test]
        public void CalculateSizes_WordsWithSameFrequencyHaveSameSize()
        {
            var words = new[]
            {
                new WordData("кот", 5),
                new WordData("собака", 5)
            };

            var result = calculator.CalculateSizes(words);

            result.Should().BeEquivalentTo
            (new[]
                {
                    new WordData("кот", 5, 1.0),
                    new WordData("собака", 5, 1.0)
                }
            );
        }

            [Test]
        public void CalculateSizes_ReturnsEmptyDictionary_WhenInputIsEmpty()
        {
            var result = calculator.CalculateSizes(Array.Empty<WordData>());

            result.Should().BeEmpty();
        }
    }
}
