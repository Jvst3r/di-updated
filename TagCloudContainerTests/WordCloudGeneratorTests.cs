using FluentAssertions;
using TagCloudContainer.Configurations;
using TagCloudContainer.Models;
using TagCloudContainer.Services;

namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordCloudGeneratorTests
    {

        [TestCase(0, 10)]
        [TestCase(0.25, 20)]
        [TestCase(0.5, 30)]
        [TestCase(0.75, 40)]
        [TestCase(1, 50)]
        public void CalculateFontSize_ReturnsExpectedFontSize(
            double relativeSize,
            double expectedSize)
        {
            var settings = new WordCloudSettings(
                MinFontSize: 10,
                MaxFontSize: 50);

            var word = new WordData("кот", 5, relativeSize);

            var result = WordCloudGenerator.CalculateFontSize(word, settings);

            result.Should().Be(expectedSize);
        }

        [Test]
        public void CalculateFontSize_Throws_WhenRelativeSizeIsNull()
        {
            var settings = new WordCloudSettings();
            var word = new WordData("кот", 5);

            Action act = () =>
                WordCloudGenerator.CalculateFontSize(word, settings);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}
