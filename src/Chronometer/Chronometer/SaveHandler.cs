using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Chronometer
{
    public class SaveHandler
    {
        private string defaultsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Chronometer");
        private string defaultsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Chronometer", "defualts.json");
        private JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        private DefaultsData data;

        public SaveHandler()
        {
            //make sure save exists

            if (Directory.Exists(defaultsDir))
            {
                string jsonString = File.ReadAllText(defaultsFile);
                data = JsonSerializer.Deserialize<DefaultsData>(jsonString);
            }
            else
            {
                data = new DefaultsData();
                Directory.CreateDirectory(defaultsDir);
                saveData();


            }
        }
        public DefaultsData getDefaults()
        {
            return data;
        }
        public void saveDefaults(DefaultsData data)
        {
            this.data = data;
            saveData();
        }
        private void saveData()
        {
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(defaultsFile, jsonString);
        }
    }
}
