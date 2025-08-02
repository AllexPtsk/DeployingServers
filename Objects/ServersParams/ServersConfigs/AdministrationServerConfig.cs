using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class AdministrationServerConfig : JSONServerConfig
    {
        public AdministrationServerConfig(string path) : base(path)
        {
        }

        [ConfigPath("HOST"), NeedRestart]
        [Description("Адрес сервера")]
        public string? Host  { get; set; }

        [ConfigPath("AvroraUrl")]
        [Description("Сервер Аврора")]
        public string? AvroraUrl  { get; set; }

        [ConfigPath("AvroraEMSUrl")]
        [Description("Сервер EMS (если отличается от Авроры)")]
        public string? AvroraEMSUrl { get; set; }

        [ConfigPath("SaylauRegionsUrl")]
        [Description("Список регионов сервера Избирателей")]
        public string? SaylauRegionsUrl { get; set; }

        [ConfigPath("Region")]
        [Description("Регион пользователя для версии С5")]
        public UInt16 Region { get; set; }

        public override List<string> Check(IEnumerable<ServerConfig> confs)
        {
            List<string> result = [];

            foreach (ServerConfig config in confs)
            {
                if (config is AvroraServerConfig avrora)
                {
                    if (HostParam.GetHostFromString(AvroraUrl, out var host))
                    {
                        if (host.Port != avrora.AvroraHttpPort)
                            result.Add($"Порт Сервера Авроры {avrora.AvroraHttpPort} - в настройках {host.Port}");
                    }
                    else
                        result.Add($"Не указан или неверный формат настройки \"Сервер Аврора\"");

                    if (!string.IsNullOrWhiteSpace(AvroraEMSUrl))
                    {
                        if (HostParam.GetHostFromString(AvroraEMSUrl, out var emsHost))
                        {
                            if (emsHost.Port != avrora.EmsPort)
                                result.Add($"Порт Сервера Авроры EMS {avrora.EmsPort} - в настройках {emsHost.Port}");
                        }
                    }
                    else
                    {
                        if (host != null && host.Port != avrora.EmsPort)
                            result.Add($"Порт Сервера Авроры EMS {avrora.EmsPort} - в настройках {host.Port}");
                    }
                }
                else if (config is SaylauServerConfig saylau)
                {
                    if (HostParam.GetHostFromString(SaylauRegionsUrl, out var host))
                    {
                        if (HostParam.GetHostFromString(saylau.Url, out var saylauHost) && host.Port != saylauHost.Port)
                            result.Add($"Порт Сервера Saylau {saylauHost.Port} - в настройках {host.Port}");
                    }
                    else
                        result.Add($"Не указан или неверный формат настройки \"Список регионов сервера Избирателей\"");
                }
            }
            return result;
        }
    }
}
