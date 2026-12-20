namespace TagCloudContainer.Client;

public record CommandLineOptions(
    string StopWordsPath,
    string[] GenerationArgs);