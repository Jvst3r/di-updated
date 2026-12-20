using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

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
