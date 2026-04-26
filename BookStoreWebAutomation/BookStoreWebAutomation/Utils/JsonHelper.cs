using Newtonsoft.Json;
using System;
using System.IO;

namespace BookStoreWebAutomation.Utils
{
    public static class JsonHelper
    {
        public static T ReadJson<T>(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = Path.Combine(baseDir, "TestData", fileName);

            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }   
}