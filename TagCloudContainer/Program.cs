using Autofac;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Processing;
using TagCloudContainer.Services;
using TagCloudContainer.Sources;

var builder = new ContainerBuilder();

// Регистрация компонентов
builder.RegisterType<FileWordsSource>()
    .As<IFileWordsSource>();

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