using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class IsDirectoryAttribute: Attribute
    {
    }
}
