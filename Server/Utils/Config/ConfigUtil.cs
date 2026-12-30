using DansDevTools.Configuration;
using DansDevTools.Helpers;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;
using System.Reflection;

namespace DansDevTools.Utils.Config
{
    [Injectable(InjectionType.Singleton)]
    public class ConfigUtil
    {
        private const string FILENAME_CONFIG = "config.json";

        protected virtual string ConfigFileDirectory => ServerModDirectory;

        private string _serverModDirectory = null!;
        public string ServerModDirectory
        {
            get
            {
                if (_serverModDirectory == null)
                {
                    _serverModDirectory = GetServerModDirectory();
                }

                return _serverModDirectory;
            }
        }

        private ModConfig _currentConfig = null!;
        public ModConfig CurrentConfig
        {
            get
            {
                if (_currentConfig == null)
                {
                    _currentConfig = GetObject<ModConfig>(FILENAME_CONFIG);
                }

                return _currentConfig;
            }
        }

        private ModHelper _modHelper;

        public ConfigUtil(ModHelper modHelper)
        {
            _modHelper = modHelper;
        }

        private string GetServerModDirectory()
        {
            return _modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        }

        public void SaveConfigToDisk()
        {
            SaveObject(CurrentConfig, FILENAME_CONFIG);
        }

        private T GetObject<T>(string filename)
        {
            string fileText = File.ReadAllText(Path.Combine(ConfigFileDirectory, filename));
            T? obj = ConfigHelpers.DeserializeAndInitializeMissingFields<T>(fileText);
            if (obj == null)
            {
                throw new InvalidOperationException($"Could not deserialize {filename}");
            }

            return obj;
        }

        private void SaveObject<T>(T obj,  string filename)
        {
            if (obj == null)
            {
                throw new InvalidOperationException($"Cannot not serialize null object to {filename}");
            }

            string configPath = Path.Combine(ConfigFileDirectory, filename);
            File.WriteAllText(configPath, ConfigHelpers.SerializePretty(obj));
        }
    }
}
