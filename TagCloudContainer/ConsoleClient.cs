using Autofac.Features.Indexed;
using TagCloudContainer.Configurations;
using TagCloudContainer.Interfaces;
using TagCloudContainer.Services;

namespace TagCloudContainer
{
    public class ConsoleClient(
        WordCloudDataPreparer preparer,
        WordCloudGenerator generator,
        IIndex<string, IImageSaver> imageSavers,
        SettingsReader settingsReader)
    {
        public int Run(string[] args)
        {
            if (args.Length < 3)
            {
                Console.Error.WriteLine(
                    "Использование: TagCloudContainer " +
                    "[--stopwords <stopwords.txt>] " +
                    "<input.txt> <outputDirectory> <settings.json> [...]");

                return 1;
            }
            try
            {
                var inputPath = args[0];
                var outputDirectory = args[1];
                var settingsPaths = args.Skip(2);
                GenerateClouds(inputPath, outputDirectory, settingsPaths);
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);

                return 1;
            }
        }

        private void GenerateClouds(string inputPath,
            string outputDirectory,
            IEnumerable<string> settingsPaths)
        {
            Directory.CreateDirectory(outputDirectory);

            var cloudData = preparer.Prepare(inputPath);

            foreach (var settingsPath in settingsPaths)
            {
                var settings = settingsReader.Read(settingsPath);

                var format = settings.ImageFormat.Trim().ToLowerInvariant();

                if (string.IsNullOrEmpty(format) ||
                     !imageSavers.TryGetValue(format, out var imageSaver))
                {
                    throw new ArgumentException(
                        $"Неизвестный формат изображения -{format}");
                }

                using var bitmap = generator.Generate(cloudData, settings);

                var fileName = Path.GetFileNameWithoutExtension(settingsPath);
                var outputPath = Path.Combine(outputDirectory, $"{fileName}.{format}");

                imageSaver.Save(bitmap, outputPath);

                Console.WriteLine($"Изображение сохранено в {outputPath}");
            }
        }
    }
}
