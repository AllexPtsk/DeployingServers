using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public abstract class ServerConfig
    {
        protected readonly string? _path;
        public bool NeedRestart { get; set; } = false;
        protected ServerConfig(string path)
        {
            _path = path;
        }

        public abstract void Save(string? path = null);

        public virtual void ApplyChanges(Dictionary<PropertyInfo, object> newValues)
        {
            foreach (var pair in newValues)
            {
                var prop = pair.Key;
                var oldValue = prop.GetValue(this);
                var targetType = prop.PropertyType;

                
                if (targetType == typeof(List<string>) && pair.Value is List<string> newStrings)
                {
                    if (oldValue is null || (oldValue is List<string> oldStrings && !oldStrings.SequenceEqual(newStrings)))
                    {
                        prop.SetValue(this, newStrings);
                        if (prop.GetCustomAttribute<NeedRestartAttribute>() != null)
                            NeedRestart = true;
                    }
                }
                else
                {
                    object? parsedValue = ConvertString(pair.Value.ToString(), targetType);
                    if (parsedValue == null) continue;

                    if (!Equals(oldValue, parsedValue))
                    {
                        prop.SetValue(this, parsedValue);
                        if (prop.GetCustomAttribute<NeedRestartAttribute>() != null)
                            NeedRestart = true;
                    }

                }

                
            }
        }

        private object? ConvertString(string text, Type targetType)
        {
            try
            {
                if (targetType == typeof(string)) return text;
                if (targetType == typeof(UInt16)) return UInt16.Parse(text);
                if (targetType == typeof(bool)) return bool.Parse(text);
                if (targetType.IsEnum) return Enum.Parse(targetType, text);
                return Convert.ChangeType(text, targetType);
            }
            catch
            {
                return null;
            }
        }

        public virtual List<string>? GetAdditionFiles()
        {
            return null;
        }

        public abstract List<string> Check(IEnumerable<ServerConfig> confs);
    }
}
