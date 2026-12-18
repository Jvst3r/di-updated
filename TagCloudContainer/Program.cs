using Autofac;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Processing;
using TagCloudContainer.Services;
using TagCloudContainer.Sources;

var builder = new ContainerBuilder();

builder.RegisterType<WordCloudGenerator>();

builder.RegisterInstance(new StopWordProcessor(new[] { "и", "в", "на", "с", "к", "из", "по" }))
    .As<IWordProcessor>();

builder.RegisterType<FileWordsSource>()
    .As<IFileWordsSource>();

builder.RegisterType<LowerCaseWordProcessor>()
    .As<IWordProcessor>();

builder.RegisterType<WordPreProcessor>()
    .As<IWordPreProcessor>();

builder.RegisterType<WordCounter>()
    .As<IWordCounter>();

builder.RegisterType<WordSizeCalculator>()
    .As<IWordSizeCalculator>();

builder.RegisterType<WordCloudDataPreparer>();

using var container = builder.Build();

using var scope = container.BeginLifetimeScope();

var preparer = scope.Resolve<WordCloudDataPreparer>();