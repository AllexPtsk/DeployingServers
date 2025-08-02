using DeployingServers.Objects.Attributes;
using DeployingServers.Objects.Enums;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects.ServersParams
{
    public class ServerParam
    {
        #region Fields

        private string? serverPath;
        private Process? process;
        
        #endregion

        #region Properties

        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public virtual ServerType ServerType { get; set; } = ServerType.Unknown;
        public string? ServerPath
        {
            get { return serverPath; }
            set
            {
                serverPath = value;
                RefreshTypeAndConfig();
            }
        }
        public FileVersionInfo? FileVersionInfo { get; set; }
        public ServerConfig? ServerConfig { get; set; }
        public Process? Process
        {
            get => process;
            set
            {
                if (process != null)
                    process.Exited -= Process_Exited;

                process = value;

                if (process != null)
                {
                    process.EnableRaisingEvents = true;
                    process.Exited += Process_Exited;
                }
                if (ServerConfig != null)
                    ServerConfig.NeedRestart = false;
                ProcessChanged?.Invoke(this, value);
            }
        }

        #region ReadOnly Properties

        public string ExeFileName
        {
            get
            {
                if (ServerType == ServerType.Unknown)
                    return string.Empty;
                var atr = ServerTypeResolver.GetAttributeValue<ExeFileNameAttribute>(ServerType);
                if (atr == null)
                    return string.Empty;
                return atr.FileName;
            }
        }

        public string ConfigFileName
        {
            get
            {
                if (ServerType == ServerType.Unknown)
                    return string.Empty;
                var atr = ServerTypeResolver.GetAttributeValue<ConfigFileNameAttribute>(ServerType);
                if (atr == null)
                    return string.Empty;
                return atr.FileName;
            }
        }

        #endregion
        
        #endregion

        #region Events
        public event EventHandler<Process?>? ProcessChanged;
        #endregion

        #region Methods
        
        #region Private
        private void Process_Exited(object? sender, EventArgs e)
        {
            Process = null;
        }

        #endregion
        
        public void RefreshTypeAndConfig()
        {
            if (ServerTypeResolver.TryGetProjectTypeFromDirectory(ServerPath, out var detectedType))
            {
                ServerType = detectedType;

                if (detectedType != ServerType.Unknown)
                {
                    if (string.IsNullOrWhiteSpace(Name))
                        Name = ServerType.ToString();

                    var exeFilePath = Path.Combine(ServerPath, ExeFileName);
                    if (File.Exists(exeFilePath))
                        FileVersionInfo = FileVersionInfo.GetVersionInfo(exeFilePath);
                    var configFilePath = Path.Combine(ServerPath, ConfigFileName);
                    if (File.Exists(configFilePath))
                    {
                        Type configType = ServerTypeResolver.GetAttributeValue<ConfigServerTypeAttribute>(detectedType)?.ConfigType;
                        if (configType != null)
                            ServerConfig = Activator.CreateInstance(configType, configFilePath) as ServerConfig;
                    }
                }
            }
        }

        public void BackupServer(out string? retDir)
        {
            try
            {
                retDir = null;
                if (!Directory.Exists(ServerPath))
                    throw new Exception($"Каталог \"{ServerPath}\" не существует");
                var backupDirName = $"{ServerPath}_backup{DateTime.Now.ToString("dd-MM-yyyy HH_mm_ss")}";
                if (Directory.Exists(backupDirName))
                    Directory.Delete(backupDirName, true);
                Directory.Move(ServerPath, backupDirName);
                Directory.CreateDirectory(ServerPath);
                retDir = backupDirName;
            }
            catch (Exception ex) 
            {
                throw new Exception($"Ошибка выполения резервной копии: {ex.Message}");
            }
        }

        public void RestoreAdditionData(string sourseDir, out List<string>? error)
        {
            error = null;
            
            List<string>? names = ServerConfig?.GetAdditionFiles();
            if (names == null || names.Count == 0) 
                return;
            
            foreach (var name in names)
            {
                var sourPath = Path.Combine(sourseDir, name);
                var destPath = Path.Combine(ServerPath, name);
                try
                {
                    if (File.Exists(sourPath))
                        File.Copy(sourPath, destPath, true);
                    else if (Directory.Exists(sourPath))
                        IOHelper.CopyDirectory(sourPath, destPath);
                    else
                        throw new Exception("Не найден");
                }
                catch (Exception ex)
                {
                    if (error == null)
                        error = new List<string>();
                    error.Add($"{name}: {ex.Message}");
                }
            }
        }

        #endregion
    }
}
