using DeployingServers.Objects.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class JSONServerConfig : ServerConfig
    {
        private JObject? _root;
        public JSONServerConfig(string path) : base(path)
        {
            string json = File.ReadAllText(path);
            _root = JObject.Parse(json);

            FillPropertiesFromJson(this);
        }

        private void FillPropertiesFromJson(object target)
        {
            if (_root == null) return;

            var props = target.GetType().GetProperties();

            foreach (var prop in props)
            {
                var attr = prop.GetCustomAttributes(typeof(ConfigPathAttribute), false)
                               .FirstOrDefault() as ConfigPathAttribute;

                if (attr == null) continue;

                try
                {
                    var token = _root.SelectToken(attr.XPath);
                    if (token != null)
                    {
                        var value = token.ToObject(prop.PropertyType);
                        prop.SetValue(target, value);
                    }
                }
                catch
                {
                    // пропускаем ошибку
                }
            }
        }

        public override void Save(string? pathOverride = null)
        {
            if (_root == null)
                throw new Exception("Конфигурация не загружена");
            if (pathOverride != null && !Directory.Exists(Path.GetDirectoryName(pathOverride)))
                throw new Exception($"Не найден каталог {Path.GetDirectoryName(pathOverride)}");

            foreach (var prop in this.GetType().GetProperties())
            {
                var attr = prop.GetCustomAttributes(typeof(ConfigPathAttribute), false)
                               .FirstOrDefault() as ConfigPathAttribute;
                if (attr == null) continue;

                var value = prop.GetValue(this);
                if (value == null) continue;

                SetTokenValue(attr.XPath, JToken.FromObject(value));
            }

            string path = pathOverride ?? _path;
            File.WriteAllText(path, _root.ToString(Formatting.Indented));
        }

        private void SetTokenValue(string path, JToken value)
        {
            if (_root == null) return;

            var token = _root.SelectToken(path);
            if (token != null)
            {
                token.Replace(value);
            }
            else
            {
                var parts = path.Split('.');
                JToken current = _root;
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    if (current[parts[i]] == null)
                        current[parts[i]] = new JObject();

                    current = current[parts[i]];
                }

                current[parts.Last()] = value;
            }
        }

        public override List<string> Check(IEnumerable<ServerConfig> confs)
        {
            return [];
        }
    }
}
