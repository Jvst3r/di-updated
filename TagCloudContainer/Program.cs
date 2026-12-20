using Autofac;
using System.Drawing;
using TagCloudContainer;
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
builder.RegisterType<ConsoleClient>();
builder.RegisterInstance<Func<Point, ICircularCloudLayouter>>(
    center => new CircularCloudLayouter(center));
#endregion
    #region Client Work
using var container = builder.Build();

using var scope = container.BeginLifetimeScope();

var client = scope.Resolve<ConsoleClient>();

return client.Run(args);
#endregion

