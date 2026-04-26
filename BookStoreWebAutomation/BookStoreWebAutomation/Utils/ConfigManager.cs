using System.Configuration;

namespace BookStoreWebAutomation.Utils
{
    public class ConfigManager
    {
        private static ConfigManager instance;

        private ConfigManager() { }

        public static ConfigManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new ConfigManager();

                return instance;
            }
        }

        public string Get(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }
    }
}