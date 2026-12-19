using FluentAssertions;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Processing;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordPreProcessorsTests
    {
        [Test]
        public void ProcessWords_ConvertsWordsToLowerCase()
        {
            var processor = new WordPreProcessor
            (
                new IWordProcessor[]
                {
                    new LowerCaseWordProcessor()
                }
            );

            var result = processor.ProcessWords(new[] { "КОТ", "Собака", "дерево" });

            result.Should().Equal("кот", "собака", "дерево");
        }

        [Test]
        public void ProcessWords_WithoutProcessors_ReturnsOriginalWords()
        {
            var processor = new WordPreProcessor(Array.Empty<IWordProcessor>());

            var result = processor.ProcessWords(new[] { "КОТ", "Собака" });

            result.Should().Equal("КОТ", "Собака");
        }

        [Test]
        public void ProcessWords_AppliesAllProcessorsInOrder()
        {
            var processor = new WordPreProcessor
            (
                new IWordProcessor[]
                {
                    new TrimWordProcessor(),
                    new LowerCaseWordProcessor(),
                    new StopWordProcessor(new[] { "и" })
                }
            );

            var result = processor.ProcessWords(
                new[] { " КОТ ", " И ", "СОБАКА" });

            result.Should().Equal("кот", "собака");
        }
    }
}
