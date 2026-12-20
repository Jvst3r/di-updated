namespace TagCloudContainer.Client;

public static class CommandLineParser
{
    public static CommandLineOptions Parse(string[] args)
    {
        var defaultStopWordsPath = Path.Combine(
            AppContext.BaseDirectory,
            "Resources",
            "stopwords.txt");

        if (args.FirstOrDefault() != "--stopwords")
            return new CommandLineOptions(defaultStopWordsPath, args);

        if (args.Length < 2 || string.IsNullOrWhiteSpace(args[1]))
            throw new ArgumentException(
                "Не указан путь к файлу исключаемых слов");

        return new CommandLineOptions(args[1], args.Skip(2).ToArray());
    }
}