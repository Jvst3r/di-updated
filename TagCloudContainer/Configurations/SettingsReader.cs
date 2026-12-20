using System.Text.Json;

namespace TagCloudContainer.Configurations
{
    public class SettingsReader
    {
        public WordCloudSettings Read(string path)
        {
            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<WordCloudSettings>(json)
                ?? throw new InvalidOperationException(
                    "Не удалось прочитать настройки облака");
        }
    }
}
