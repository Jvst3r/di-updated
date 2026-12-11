using TagCloudContainer.Models;
using FluentAssertions;

namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordSizeCalculatorTests
    {

        [Test]
        public void CalculateSizes_MoreFrequentWordGetsLargerSize()
        {
            var calculator = new WordSizeCalculator();

            var words = new Dictionary<string, int>
            {
                { "кот", 2 },
                { "собака", 10 }
            };

            var result = calculator.CalculateSizes(words);

            result["собака"].Should().BeGreaterThan(result["кот"]);
        }

        [Test]
        public void CalculateSizes_WordsWithSameFrequencyHaveSameSize()
        { 
            var calculator = new WordSizeCalculator();

            var words = new Dictionary<string, int>
            {
                { "кот", 5 },
                { "собака", 5 }
            };

            var result = calculator.CalculateSizes(words);

            result["кот"].Should().Be(result["собака"]);
        }

        [Test]
        public void CalculateSizes_ReturnsEmptyDictionary_WhenInputIsEmpty()
        {
            var calculator = new WordSizeCalculator();

            var result = calculator.CalculateSizes(
                new Dictionary<string, int>());

            result.Should().BeEmpty();
        }
    }
}
