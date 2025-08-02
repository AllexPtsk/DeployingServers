using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ConfigFileNameAttribute: Attribute
    {
        public string FileName { get; }

        public ConfigFileNameAttribute(string filename)
        {
            FileName = filename;
        }
    }
}
