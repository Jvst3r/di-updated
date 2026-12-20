using Autofac;
using TagCloudContainer;

var stopWordsPath = Path.Combine(
    AppContext.BaseDirectory,
    "Resources",
    "stopwords.txt");

using var container = ContainerConfig.BuildContainer(stopWordsPath);
using var scope = container.BeginLifetimeScope();

var client = scope.Resolve<ConsoleClient>();

return client.Run(args);