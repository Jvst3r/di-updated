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

var sourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");




#region Register Word Processors

builder.RegisterType<TrimWordProcessor>()
    .As<IWordProcessor>();

builder.RegisterType<LowerCaseWordProcessor>()
    .As<IWordProcessor>();

var stopWordsPath = Path.Combine(sourcesPath, "stopwords.txt");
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
var settings = new WordCloudSettings();

var inputPath = Path.Combine(sourcesPath, "words.txt");

var prepareResult = preparer.Prepare(inputPath);
using var bitmap = cloudGenerator.Generate(prepareResult, settings);

var outputPath = Path.Combine(sourcesPath, $"result{Guid.NewGuid():N}.png");

imageSaver.Save(bitmap, outputPath);
Console.WriteLine($"Изображение сохранено в {outputPath}");
#endregion

