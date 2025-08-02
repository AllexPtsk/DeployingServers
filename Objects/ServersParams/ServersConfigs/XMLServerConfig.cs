using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class XMLServerConfig: ServerConfig
    {
        protected readonly XDocument? _document;
        public XMLServerConfig(string path): base(path) 
        {
             _document = XDocument.Load(path);
             FillPropertiesFromXml();
        }

        private void FillPropertiesFromXml()
        {
            if (_document != null)
            {
                var props = this.GetType().GetProperties();

                foreach (var prop in props)
                {
                    var attr = prop.GetCustomAttributes(typeof(ConfigPathAttribute), false)
                                   .FirstOrDefault() as ConfigPathAttribute;
                    if (attr == null) continue;

                    try
                    {
                        var node = _document.XPathSelectElement(attr.XPath);
                        if (node != null)
                        {
                            var converted = Convert.ChangeType(node.Value, prop.PropertyType);
                            prop.SetValue(this, converted);
                        }
                    }
                    catch
                    {
                        // пропускаем
                    }
                }
            }
        }

        public override void Save(string? pathOverride = null)
        {
            if (_document == null)
                throw new Exception("Конфигурация не загружена");
            if (pathOverride != null && !Directory.Exists(Path.GetDirectoryName(pathOverride)))
                throw new Exception($"Не найден каталог {Path.GetDirectoryName(pathOverride)}");

            foreach (var prop in this.GetType().GetProperties())
            {
                var attr = prop.GetCustomAttributes(typeof(ConfigPathAttribute), false)
                               .FirstOrDefault() as ConfigPathAttribute;
                if (attr == null) continue;

                var node = _document.XPathSelectElement(attr.XPath);
                if (node != null)
                {
                    var value = prop.GetValue(this)?.ToString();
                    node.Value = value ?? string.Empty;
                }
                else
                {
                    // ❗ если элемент не найден — можно создать? пока пропускаем
                }
            }

            string path = pathOverride ?? _path;
            _document.Save(path);

        }

        public override List<string> Check(IEnumerable<ServerConfig> confs)
        {
            return [];
        }
    }
}
