using Autofac;
using FluentAssertions;
using SkiaSharp;
using System.Text.Json;
using TagCloudContainer;
using TagCloudContainer.Configurations;

namespace TagCloudContainerTests;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class IntegrationTests
{
    private readonly string directory = Directory.CreateTempSubdirectory().FullName;

    private string inputPath = null!;
    private string stopWordsPath = null!;
    private string outputDirectory = null!;

    private IContainer container = null!;
    private ConsoleClient client = null!;

    [SetUp]
    public void SetUp()
    {
        inputPath = Path.Combine(directory, "words.txt");
        stopWordsPath = Path.Combine(directory, "stopwords.txt");
        outputDirectory = Path.Combine(directory, "Results");

        File.WriteAllLines(inputPath,
        [
            "Кот", "кот", "КОТ",
            "собака", "Собака",
            "дерево", "и", "на"
        ]);

        File.WriteAllLines(stopWordsPath, ["и", "на"]);
        var stopWords = File.ReadAllLines(stopWordsPath);

        container = ContainerConfig.BuildContainer(stopWords);
        client = container.Resolve<ConsoleClient>();
    }

    [Test]
    public void Run_CreatesPng_WhenInputIsValid()
    {
        var settings = new WordCloudSettings();

        var settingsPath = CreateSettingsFile("light.json", settings);

        var result = client.Run(
            [inputPath, outputDirectory, settingsPath]);

        var imagePath = Path.Combine(outputDirectory, "light.png");

        result.Should().Be(0);
        File.Exists(imagePath).Should().BeTrue();

        using var bitmap = SKBitmap.Decode(imagePath);

        bitmap.Should().NotBeNull();
        bitmap.Width.Should().Be(settings.Width);
        bitmap.Height.Should().Be(settings.Height);

        bitmap.Pixels.Should()
            .Contain(
            pixel => pixel != SKColor.Parse(settings.BackgroundColor));
    }

    [Test]
    public void Run_CreatesSeveralImages_WhenSeveralSettingsProvided()
    {
        var lightPath = CreateSettingsFile( "light.json",
            new WordCloudSettings(Width: 800, Height: 600));

        var darkPath = CreateSettingsFile("dark.json",
            new WordCloudSettings(
                Width: 1200,
                Height: 800,
                BackgroundColor: "#000000",
                TextColor: "#FFFFFF"));

        var result = client.Run(
            [inputPath, outputDirectory, lightPath, darkPath]);

        result.Should().Be(0);

        using var lightImage = SKBitmap.Decode(
            Path.Combine(outputDirectory, "light.png"));

        using var darkImage = SKBitmap.Decode(
            Path.Combine(outputDirectory, "dark.png"));

        lightImage.Should().NotBeNull();
        darkImage.Should().NotBeNull();

        lightImage.Width.Should().Be(800);
        lightImage.Height.Should().Be(600);

        darkImage.Width.Should().Be(1200);
        darkImage.Height.Should().Be(800);

        darkImage.GetPixel(0, 0)
            .Should()
            .Be(SKColors.Black);
    }

    [Test]
    public void Run_ReturnsError_WhenInputFileDoesNotExist()
    {
        var missingPath = Path.Combine(directory, "missing.txt");

        var settingsPath = CreateSettingsFile("light.json",
            new WordCloudSettings());

        var result = client.Run(
            [missingPath, outputDirectory, settingsPath]);

        result.Should().Be(1);

        var imagePath = Path.Combine(outputDirectory, "light.png");

        File.Exists(imagePath).Should().BeFalse();
    }

    [Test]
    public void Run_ReturnsError_WhenImageFormatIsUnsupported()
    {
        var settings = new WordCloudSettings(ImageFormat: "pdf");

        var settingsPath = CreateSettingsFile("cloud.json", settings);

        var result = client.Run(
            [inputPath, outputDirectory, settingsPath]);

        result.Should().Be(1);

        Directory.GetFiles(outputDirectory)
            .Should()
            .BeEmpty();
    }

    [TearDown]
    public void TearDown()
    {
        container?.Dispose();
        Directory.Delete(directory, recursive: true);
    }

    private string CreateSettingsFile(
    string fileName,
    WordCloudSettings settings)
    {
        var path = Path.Combine(directory, fileName);

        var json = JsonSerializer.Serialize(settings);

        File.WriteAllText(path, json);

        return path;
    }
}