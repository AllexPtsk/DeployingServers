using DeployingServers.Objects.Attributes;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.Enums
{
    public enum ServerType
    {
        Unknown,

        [ConfigServerType(typeof(AvroraServerConfig))]
        [ExeFileName("AvroraServer.exe")]
        [ConfigFileName("AvroraServer.exe.config")]
        AvroraServer,

        [ConfigServerType(typeof(APIGatewayServerConfig))]
        [ExeFileName("ApiGateway.exe")]
        [ConfigFileName("appsettings.json")]
        APIGateway,

        [ConfigServerType(typeof(AdministrationServerConfig))]
        [ExeFileName("Avrora6NET.Admin.exe")]
        [ConfigFileName("appsettings.json")]
        Administration,

        [ConfigServerType(typeof(SaylauServerConfig))]
        [ExeFileName("Integro.Saylau.UI.exe")]
        [ConfigFileName("appsettings.json")]
        Saylay,

        SituationCenterBack,
        SituationCenterFront
    }
}
