using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DeployingServers.Objects
{
    public class HostParam
    {
        public string Schema { get; set; } = null!;
        public string HostName { get; set; } = null!;
        public int Port { get; set; }
        public string Path { get; set; }
        public string Query { get; set; }

        static string pattern = @"^(?<scheme>[a-zA-Z][a-zA-Z0-9+.-]*)://(?<host>[^:/?#]+)(?::(?<port>\d+))?(?<path>/[^?#]*)?(?:\?(?<query>[^#]*))?$";
        public static bool GetHostFromString(string str, out HostParam? host)
        {
            host = null;
            var match = Regex.Match(str, pattern, RegexOptions.None, TimeSpan.FromMilliseconds(150));
            if (match.Success) 
            {
                host = new HostParam() 
                {
                    Schema = match.Groups["scheme"].Value, 
                    HostName = match.Groups["host"].Value, 
                    Port = string.IsNullOrWhiteSpace(match.Groups["port"].Value) ? GetPortByScheme(match.Groups["scheme"].Value) : int.Parse(match.Groups["port"].Value),
                    Path = match.Groups["path"].Value,
                    Query = match.Groups["query"].Value
                };
                return true;
            }
            return false;
        }

        public static int GetPortByScheme(string value)
        {
            return value switch
            {
                "http" => 80,
                "https" => 443,
                _ => 0
            };
        }
    }
}
