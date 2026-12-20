using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TagCloudContainer.Configurations;

namespace TagCloudContainerTests
{
    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class SettingsReaderTests
    {
        private readonly string path = Path.GetTempFileName();
        private readonly SettingsReader reader = new();

        [Test]
        public void Read_ReturnsSettings_WhenJsonIsValid()
        {
            var json = 
            """
            {
                "Width": 1200,
                "Height": 900,
                "MinFontSize": 15,
                "MaxFontSize": 100,
                "FontFamily": "Georgia",
                "BackgroundColor": "#000000",
                "TextColor": "#FFFFFF"
            }
            """;

            File.WriteAllText(path, json);

            var result = reader.Read(path);

            result.Should().BeEquivalentTo(
                new WordCloudSettings
                (
                    1200, 900, 15, 100,
                    "Georgia", "#000000", "#FFFFFF"
                ));
        }

        [Test]
        public void Read_Throws_WhenJsonIsNull()
        {
            File.WriteAllText(path, "null");

            Action act = () => reader.Read(path);

            act.Should().Throw<InvalidOperationException>();
        }

        [TearDown]
        public void TearDown()
        {
            File.Delete(path);
        }
    }
}
