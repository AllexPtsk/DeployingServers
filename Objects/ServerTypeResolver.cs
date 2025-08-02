using DeployingServers.Objects.Attributes;
using DeployingServers.Objects.Enums;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects
{
    public static class ServerTypeResolver
    {
        public static bool TryGetProjectTypeFromDirectory(string directoryPath, out ServerType detectedType)
        {
            detectedType = ServerType.Unknown;

            if (!Directory.Exists(directoryPath))
                return false;

            // Получаем список файлов в каталоге
            var fileNames = Directory
                .EnumerateFiles(directoryPath)
                .Select(Path.GetFileName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var matches = new List<ServerType>();

            foreach (ServerType pt in Enum.GetValues(typeof(ServerType)))
            {
                if (pt == ServerType.Unknown)
                    continue;

                string exeFileName = GetAttributeValue<ExeFileNameAttribute>(pt)?.FileName;
                if (exeFileName != null && fileNames.Contains(exeFileName))
                    matches.Add(pt);
            }

            if (matches.Count != 1)
                return false;

            detectedType = matches[0];

            return true;
        }

        public static bool TryGetProjectTypeFromZip(string zipPath, out ServerType type)
        {
            type = ServerType.Unknown;

            if (!File.Exists(zipPath))
                return false;

            using FileStream zipFileStream = File.OpenRead(zipPath);
            using ZipArchive archive = new ZipArchive(zipFileStream, ZipArchiveMode.Read, leaveOpen: true);

            // Собираем список всех файлов с путями в архиве, включая вложенные ZIP
            var fileMap = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
            CollectAllFilesRecursively(archive, fileMap);

            // Поиск соответствий по ExeFileName
            var matchedTypes = new List<ServerType>();
            foreach (ServerType pt in Enum.GetValues(typeof(ServerType)))
            {
                if (pt == ServerType.Unknown)
                    continue;

                string exeFile = GetAttributeValue<ExeFileNameAttribute>(pt)?.FileName;
                if (exeFile != null && fileMap.ContainsKey(exeFile))
                    matchedTypes.Add(pt);
            }

            if (matchedTypes.Count != 1)
                return false;

            type = matchedTypes[0];

            return true;
        }

        public static bool TryGetProjectTypeFromProcess( Process process, out ServerType type, out string configFilePath)
        {
            type = ServerType.Unknown;
            configFilePath = null;

            try
            {
                string exeFullPath = process.MainModule?.FileName;
                if (string.IsNullOrEmpty(exeFullPath) || !File.Exists(exeFullPath))
                    return false;

                string exeFileName = Path.GetFileName(exeFullPath);
                string exeDir = Path.GetDirectoryName(exeFullPath);

                foreach (ServerType pt in Enum.GetValues(typeof(ServerType)))
                {
                    if (pt == ServerType.Unknown)
                        continue;

                    string expectedExeName = GetAttributeValue<ExeFileNameAttribute>(pt)?.FileName;
                    if (expectedExeName == null)
                        continue;

                    if (string.Equals(exeFileName, expectedExeName, StringComparison.OrdinalIgnoreCase))
                    {
                        type = pt;

                        string configFileName = GetAttributeValue<ConfigFileNameAttribute>(pt)?.FileName;
                        if (!string.IsNullOrEmpty(configFileName))
                        {
                            string fullConfigPath = Path.Combine(exeDir, configFileName);
                            if (File.Exists(fullConfigPath))
                                configFilePath = fullConfigPath;
                        }

                        return true;
                    }
                }
            }
            catch
            {
                // В некоторых случаях доступ к process.MainModule может быть запрещён
                return false;
            }

            return false;
        }

        public static TAttr GetAttributeValue<TAttr>(ServerType type) where TAttr : Attribute
        {
            var member = typeof(ServerType).GetMember(type.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<TAttr>();
        }

        private static void CollectAllFilesRecursively(ZipArchive archive, Dictionary<string, ZipArchiveEntry> fileMap)
        {
            foreach (var entry in archive.Entries)
            {
                string fileName = Path.GetFileName(entry.FullName);

                if (!string.IsNullOrWhiteSpace(fileName) && !fileMap.ContainsKey(fileName))
                {
                    fileMap[fileName] = entry;
                }

                if (fileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    using var nestedZipStream = entry.Open();
                    using var ms = new MemoryStream();
                    nestedZipStream.CopyTo(ms);
                    ms.Position = 0;

                    try
                    {
                        using var nestedZip = new ZipArchive(ms, ZipArchiveMode.Read);
                        CollectAllFilesRecursively(nestedZip, fileMap);
                    }
                    catch
                    {
                        // не ZIP, просто игнорируем
                    }
                }
            }
        }
    }
}
