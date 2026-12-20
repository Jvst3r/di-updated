using Autofac;
using TagCloudContainer;
using TagCloudContainer.Client;

var stopWordsPath = Path.Combine(
    AppContext.BaseDirectory,
    "Resources",
    "stopwords.txt");

var options = CommandLineParser.Parse(args);

var stopWords = File.ReadAllLines(options.StopWordsPath);

using var container = ContainerConfig.BuildContainer(stopWords);

using var scope = container.BeginLifetimeScope();

var client = scope.Resolve<ConsoleClient>();

return client.Run(options.GenerationArgs);