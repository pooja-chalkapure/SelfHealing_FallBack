using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;



    namespace BookStoreWebAutomation.Utils
    {
        public class LocatorInfo
        {
            public string Type { get; set; }
            public string Value { get; set; }
        }

        public static class LocatorStore
        {
            private static readonly string filePath =
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "healed_locators.json");
            private static Dictionary<string, LocatorInfo> locators;

            static LocatorStore()
            {
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    locators = JsonConvert.DeserializeObject<Dictionary<string, LocatorInfo>>(json);
                }
                else
                {
                    locators = new Dictionary<string, LocatorInfo>();

                    // 🔥 FORCE FILE CREATION
                    File.WriteAllText(filePath, JsonConvert.SerializeObject(locators, Formatting.Indented));
                }
            }

            public static void Save(string elementName, string type, string value)
            {
                locators[elementName] = new LocatorInfo
                {
                    Type = type,
                    Value = value
                };

                File.WriteAllText(filePath, JsonConvert.SerializeObject(locators, Formatting.Indented));

                Console.WriteLine("✅ Locator saved to JSON: " + elementName);
            }

            public static LocatorInfo Get(string elementName)
            {
                return locators.ContainsKey(elementName) ? locators[elementName] : null;
            }
        }
    }

