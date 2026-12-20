using Autofac;
using System.Drawing;
using TagCloudContainer.Configurations;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Processing;
using TagCloudContainer.Services;
using TagCloudContainer.Sources;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Models.Interfaces;

var builder = new ContainerBuilder();

builder.RegisterType<WordCloudGenerator>();

var resourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");




#region Register Word Processors

builder.RegisterType<TrimWordProcessor>()
    .As<IWordProcessor>();

builder.RegisterType<LowerCaseWordProcessor>()
    .As<IWordProcessor>();

var stopWordsPath = Path.Combine(resourcesPath, "stopwords.txt");
var stopWords = File.ReadAllLines(stopWordsPath);

builder
    .RegisterInstance(
    new StopWordProcessor(stopWords))
    .As<IWordProcessor>();

#endregion
    #region Register Services
builder.RegisterType<FileWordsSource>()
    .As<IFileWordsSource>();

builder.RegisterType<WordPreProcessor>()
    .As<IWordPreProcessor>();

builder.RegisterType<WordCounter>()
    .As<IWordCounter>();

builder.RegisterType<SettingsReader>();

builder.RegisterType<WordSizeCalculator>()
    .As<IWordSizeCalculator>();

builder.RegisterType<SingleColorProvider>()
    .As<IWordColorProvider>();

builder.RegisterType<PngImageSaver>()
    .As<IImageSaver>();

builder.RegisterType<WordCloudDataPreparer>();

builder.RegisterInstance<Func<Point, ICircularCloudLayouter>>(
    center => new CircularCloudLayouter(center));
#endregion
#region Work
using var container = builder.Build();

using var scope = container.BeginLifetimeScope();

var preparer = scope.Resolve<WordCloudDataPreparer>();
var cloudGenerator = scope.Resolve<WordCloudGenerator>();
var imageSaver = scope.Resolve<IImageSaver>();
var settingsReader = scope.Resolve<SettingsReader>();

var inputPath = Path.Combine(resourcesPath, "words.txt");
var settingsPaths = Directory.GetFiles(resourcesPath, "*.json");

var cloudData = preparer.Prepare(inputPath);
foreach (var settingsPath in settingsPaths)
{
    var settings = settingsReader.Read(settingsPath);

    using var bitmap = cloudGenerator.Generate(cloudData, settings);

    var fileName = Path.GetFileNameWithoutExtension(settingsPath);
    var outputPath = Path.Combine(resourcesPath, $"{fileName}.png");

    imageSaver.Save(bitmap, outputPath);

    Console.WriteLine($"Изображение сохранено в {outputPath}");
}
#endregion

