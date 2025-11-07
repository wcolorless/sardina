using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Settings
{
    public class AppSettings
    {
        public string MyHostName { get; set; }



        public static AppSettings? GetSettings()
        {
            var appDir = Directory.GetCurrentDirectory();
            var path = Path.Combine(appDir, "AppSettings.json");

            if (!File.Exists(path))
                return null;

            var fileContent = File.ReadAllText(path);

            var obj = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(fileContent);

            return obj;
        }

        public static void UpdateSettings(AppSettings settings)
        {
            var appDir = Directory.GetCurrentDirectory();
            var path = Path.Combine(appDir, "AppSettings.json");

            var json = System.Text.Json.JsonSerializer.Serialize(settings);

            File.WriteAllText(path, json);
        }
             
    }
}
