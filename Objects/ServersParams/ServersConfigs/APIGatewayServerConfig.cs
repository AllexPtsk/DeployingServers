using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class APIGatewayServerConfig : JSONServerConfig
    {
        public APIGatewayServerConfig(string path) : base(path)
        {
        }

        [ConfigPath("Server.Endpoints"), NeedRestart]
        [Description("Адреса сервера")]
        public List<string> Endpoints  { get; set; }

        [ConfigPath("Avrora.Url")]
        [Description("Сервер Аврора")]
        public string? AvroraUrl  { get; set; }

        [ConfigPath("Avrora.EMSPort")]
        [Description("Порт сервиса Аврора EMS")]
        public int AvroraEMSPort { get; set; }

        [ConfigPath("Avrora.Signing.Url")]
        [Description("Сервис подписания")]
        public string? SigningUrl { get; set; }

        [ConfigPath("Avrora.Signing.Endpont")]
        [Description("Хост сервиса подписания")]
        public string? SigningHost { get; set; }

        [ConfigPath("Saylau.Url")]
        [Description("Сервер \"Списки избирателей\"")]
        public string? SaylauUrl { get; set; }

        [ConfigPath("SituationCenter.Url")]
        [Description("Сервер \"Ситуационный центр\"")]
        public string? SituationCenterUrl { get; set; }

        [ConfigPath("TechnicalSupport.Phone")]
        [Description("Телефон службы поддержки")]
        public string? TechnicalSupportPhone { get; set; }

        [ConfigPath("TechnicalSupport.Email")]
        [Description("Email службы поддержки")]
        public string? TechnicalSupportEmail { get; set; }

        [ConfigPath("Client.Config")]
        [Description("Тип стартовой страницы")]
        public string? ClientConfig { get; set; }

        [ConfigPath("Client.Region")]
        [Description("Номер региона для типа \"ARM\"")]
        public UInt16 ClientRegion { get; set; }

        [ConfigPath("Correspondence.HideItems")]
        [Description("Скрываемые разделы Документооборота")]
        public List<string> CorrespondenceHideItems { get; set; }

        public override List<string>? GetAdditionFiles()
        {
            return new List<string>() { "certs" };
        }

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
                        if (AvroraEMSPort == 0)
                        {
                            if (host.Port != avrora.EmsPort)
                                result.Add($"Порт сервиса Аврора-EMS {avrora.EmsPort} - в настройках {host.Port}");
                        }
                        else  
                        {
                            if (AvroraEMSPort != avrora.EmsPort)
                                result.Add($"Порт сервиса Аврора-EMS {avrora.EmsPort} - в настройках {AvroraEMSPort}");
                        }
                    }
                    else
                        result.Add($"Не указан или неверный формат настройки \"Сервер Аврора\"");

                    //Проверка сервиса подписания - нопойму что- с чем справнивать
                }
                else if (config is SaylauServerConfig saylau)
                {
                    if (HostParam.GetHostFromString(SaylauUrl, out var host))
                    {
                        if (HostParam.GetHostFromString(saylau.Url, out var saylauHost) && host.Port != saylauHost.Port)
                            result.Add($"Порт Сервера Saylau {saylauHost.Port} - в настройках {host.Port}");
                    }
                    else
                        result.Add($"Не указан или неверный формат настройки \"Списки избирателей\"");
                }
            }
            return result;
        }
    }
}
