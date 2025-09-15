using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace Parker.Utils
{
    public static class ConfigReader
    {
        private static JObject? _config;

        private static void Load()
        {
            if (_config != null) return;
            var path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "config.json");
            if (!File.Exists(path))
                throw new FileNotFoundException($"config.json not found at {path}");
            var json = File.ReadAllText(path);
            _config = JObject.Parse(json);
        }

        public static T Get<T>(string key)
        {
            Load();
            var token = _config!.SelectToken(key);
            if (token == null) throw new Exception($"Key '{key}' not found in config.json");
            return token.Value<T>()!;
        }
    }
}
