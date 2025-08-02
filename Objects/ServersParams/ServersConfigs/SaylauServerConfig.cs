using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class SaylauServerConfig : JSONServerConfig
    {
        public SaylauServerConfig(string path) : base(path)
        {
        }

        [ConfigPath("Kestrel.Endpoints.Http.Url"), NeedRestart]
        [Description("Адрес сервера")]
        public string? Url  { get; set; }

        [ConfigPath("ConnectionStrings.DefaultConnection")]
        [Description("База данных")]
        public string? DBConnectionString { get; set; }

        [ConfigPath("AuroraApiUrl")]
        [Description("Сервис Аврора-EMS")]
        public string? AvroraEMSUrl  { get; set; }

        [ConfigPath("GbdflIntegration.Url")]
        [Description("Агент ГБДФЛ")]
        public string? GBDFLUrl { get; set; }

        [ConfigPath("DistrictCode")]
        [Description("Код области по базе ГБДФЛ")]
        public int DistrictCode { get; set; }

        [ConfigPath("DistrictName.Ru")]
        [Description("Наименование области (рус)")]
        public string? DistrictNameRu { get; set; }

        [ConfigPath("DistrictName.Kz")]
        [Description("Наименование области (каз)")]
        public string? DistrictNameKz { get; set; }

        [ConfigPath("MdbExport.Path"), IsDirectory]
        [Description("Путь для работы с MDB")]
        public string? MDBPath { get; set; }

        public override List<string> Check(IEnumerable<ServerConfig> confs)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrWhiteSpace(MDBPath) || !Directory.Exists(MDBPath))
                result.Add("Не найден каталог \"Путь для работы с MDB\"");

            foreach (ServerConfig config in confs)
            {
                if (config is AvroraServerConfig avrora)
                {
                    if (HostParam.GetHostFromString(AvroraEMSUrl, out var host))
                    {
                        if (host.Port != avrora.EmsPort)
                            result.Add($"Порт Сервеиса EMS Авроры {avrora.EmsPort} - в настройках {host.Port}");
                    }
                    else
                        result.Add($"Не указан или неверный формат настройки \"Сервис Аврора-EMS\"");
                }
            }
            return result;
        }
    }
}
