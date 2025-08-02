using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ConfigServerTypeAttribute : Attribute
    {
        public Type ConfigType { get; }

        public ConfigServerTypeAttribute(Type type)
        {
            ConfigType = type;
        }
    }
}
