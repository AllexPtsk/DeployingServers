using DeployingServers.Objects.Enums;
using DeployingServers.Objects.ServersParams;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects
{
    public static class RegistryStorage
    {
        private const string BaseRegistryPath = @"Software\Integro\Applications";

        public static bool SaveServer(ServerParam server)
        {
            Guid guid = server.Id != Guid.Empty ? server.Id : Guid.NewGuid();
            try
            {
                using (RegistryKey serverKey = Registry.CurrentUser.CreateSubKey($"{BaseRegistryPath}\\{guid:B}"))
                {
                    serverKey.SetValue(nameof(server.Name), server.Name, RegistryValueKind.String);
                    serverKey.SetValue(nameof(server.ServerPath), server.ServerPath, RegistryValueKind.String);
                }
                if (server.Id == Guid.Empty)
                    server.Id = guid;
                return true;
            }
            catch 
            {
                return false;
            }
        }

        public static List<ServerParam> GetAllServers()
        {
            var servers = new List<ServerParam>();

            using (RegistryKey? baseKey = Registry.CurrentUser.OpenSubKey(BaseRegistryPath))
            {
                if (baseKey == null)
                    return servers;

                foreach (string subKeyName in baseKey.GetSubKeyNames())
                {
                    using (RegistryKey? subKey = baseKey.OpenSubKey(subKeyName))
                    {
                        if (subKey == null) continue;

                        try
                        {
                            var server = new ServerParam
                            {
                                Id = Guid.Parse(subKeyName),
                                Name = subKey.GetValue(nameof(ServerParam.Name))?.ToString() ?? "",
                                ServerPath = subKey.GetValue(nameof(ServerParam.ServerPath))?.ToString() ?? ""

                            };
                            

                            servers.Add(server);
                        }
                        catch
                        {
                            // пропустить если ошибка чтения
                        }
                    }
                }
            }

            return servers;
        }

        public static bool DeleteServer(Guid id)
        {
            try
            {
                string subKeyPath = $"{BaseRegistryPath}\\{id:B}"; // формат {guid}
                bool exists = Registry.CurrentUser.OpenSubKey(subKeyPath) != null;
                Registry.CurrentUser.DeleteSubKeyTree(subKeyPath, throwOnMissingSubKey: false);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
