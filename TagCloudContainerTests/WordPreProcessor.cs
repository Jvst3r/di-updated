using TagCloudContainer.Models;
using FluentAssertions;
namespace TagCloudContainerTests
{
    [TestFixture]
    public class WordPreProcessor
    {
        [Test]
        public void ProcessWords_ConvertsWordsToLowerCase()
        {
            var preProcessor = new WordPreProcessor(Array.Empty<string>());

            var words = new List<string>
            {
                "КОТ", "Собака", "ДЕРЕВО"
            };

            var result = preProcessor.ProcessWords(words);

            result.Should().Equal("кот", "собака", "дерево");
        }

        [Test]
        public void ProcessWords_RemovesStopWords()
        {
            var preProcessor = new WordPreProcessor(new[] { "и", "в", "на" });

            var words = new List<string>
            {
                "кот", "и", "собака", "в", "ДОМЕ"
            };

            var result = preProcessor.ProcessWords(words);

            result.Should().Equal("кот", "собака", "доме");
        }

        [Test]
        public void ProcessWords_RemovesStopWordsRegardlessOfCase()
        {
            var preProcessor = new WordPreProcessor(new[] { "и", "в" });

            var words = new List<string>
            {
                "КОТ", "И", "СОБАКА", "В"
            };

            var result = preProcessor.ProcessWords(words);

            result.Should().Equal("кот", "собака");
        }

        [Test]
        public void ProcessWords_ReturnsEmptyList_WhenAllWordsAreStopWords()
        {
            var preProcessor = new WordPreProcessor(new[] { "и", "в", "на" });

            var words = new List<string>
            {
                "и", "в", "на"
            };

            var result = preProcessor.ProcessWords(words);

            result.Should().BeEmpty();
        }
    }
}
