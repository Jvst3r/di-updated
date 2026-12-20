using TagCloudContainer.Configurations;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Services;

namespace TagCloudContainer
{
    public class ConsoleClient(
        WordCloudDataPreparer preparer,
        WordCloudGenerator generator,
        IImageSaver imageSaver,
        SettingsReader settingsReader)
    {
        public int Run(string[] args)
        {
            if (args.Length < 3)
            {
                Console.Error.WriteLine(
                    "Использование: TagCloudContainer <input.txt> " +
                    "<outputDirectory> <settings.json> [...]");

                return 1;
            }

            var inputPath = args[0];
            var outputDirectory = args[1];
            var settingsPaths = args.Skip(2);

            Directory.CreateDirectory(outputDirectory);

            var cloudData = preparer.Prepare(inputPath);

            foreach (var settingsPath in settingsPaths)
            {
                var settings = settingsReader.Read(settingsPath);

                using var bitmap = generator.Generate(cloudData, settings);

                var fileName = Path.GetFileNameWithoutExtension(settingsPath);
                var outputPath = Path.Combine(outputDirectory, $"{fileName}.png");

                imageSaver.Save(bitmap, outputPath);

                Console.WriteLine($"Изображение сохранено в {outputPath}");
            }

            return 0;
        }
    }
}
