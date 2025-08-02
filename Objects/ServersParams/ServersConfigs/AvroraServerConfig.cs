using DeployingServers.Objects.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.ServersParams.ServersConfigs
{
    public class AvroraServerConfig : XMLServerConfig
    {
        public AvroraServerConfig(string path) : base(path)
        {
        }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Common.Settings/setting[@name='Port']/value"), NeedRestart]
        [Description("Порт сервиса Документооборота")]
        public UInt16 AvroraHttpPort { get; set; }

        [ConfigPath("/configuration/userSettings/AvroraServer.Host.Settings/setting[@name='HostName']/value"), NeedRestart]
        [Description("Хост сервера Документооборота")]
        public string? AvroraHostName { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.EMS.Settings/setting[@name='Port']/value"), NeedRestart]
        [Description("Порт сервиса Администрирования")]
        public UInt16 EmsPort { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Cryptography.Settings/setting[@name='Address']/value"), NeedRestart]
        [Description("Адрес собственного сервера подписи")]
        public string? SignatureServiceAddress { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Cryptography.Settings/setting[@name='UseSignatureServer']/value"), NeedRestart]
        [Description("Использовать внешний сервер для УГСО-подписи")]
        public bool UseSignatureServer { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Cryptography.Settings/setting[@name='SignatureServerIP']/value"), NeedRestart]
        [Description("Адрес внешнего сервера для УГСО-подписи")]
        public string? SignatureServeIP { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Ariadna.Settings/setting[@name='HostName']/value"), NeedRestart]
        [Description("Хост сервиса Ариадны")]
        public string? AriadnaHostName { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Ariadna.Settings/setting[@name='Port']/value"), NeedRestart]
        [Description("Порт сервиса Ариадны")]
        public UInt16 AriadnaPort { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Ariadna.Settings/setting[@name='RepositoryFolder']/value"), IsDirectory]
        [Description("Каталог репозитория Ариадны")]
        public string? AriadnaRepositoryFolder { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.Ariadna.Settings/setting[@name='RepositoryReceiver']/value"), IsDirectory]
        [Description("Каталог ответов Ариадны")]
        public string? AriadnaRepositoryReceiver { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.IQala.Settings/setting[@name='HostName']/value"), NeedRestart]
        [Description("Хост сервиса IQala")]
        public string? IQalaHostName { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.IQala.Settings/setting[@name='Port']/value"), NeedRestart]
        [Description("Порт сервиса IQala")]
        public UInt16 IQalaPort { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.Web.IQala.Settings/setting[@name='TempFolder']/value"), IsDirectory]
        [Description("Каталог для временных файлов сервиса IQala")]
        public string? IQalaTempFolder { get; set; }

        [ConfigPath("/configuration/userSettings/Avrora.Svc.IQala.Settings/setting[@name='PortalApiUrl']/value"), NeedRestart]
        [Description("Адрес API портала IQala")]
        public string? IQalaPortalApiUrl { get; set; }

        public override List<string>? GetAdditionFiles()
        {
            return new List<string>()
            {
                "settings.dat"
            };
        }

        public override List<string> Check(IEnumerable<ServerConfig> confs)
        {
            List<string> result = [];
            if (string.IsNullOrWhiteSpace(AriadnaRepositoryReceiver) || !Directory.Exists(AriadnaRepositoryReceiver))
                result.Add("Не найден каталог \"Каталог ответов Ариадны\"");
            if (string.IsNullOrWhiteSpace(AriadnaRepositoryFolder) || !Directory.Exists(AriadnaRepositoryFolder))
                result.Add("Не найден каталог \"Каталог репозитория Ариадны\"");
            return result;
        }
    }
}
