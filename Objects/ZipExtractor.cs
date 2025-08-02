using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeployingServers.Objects
{
    public static class ZipExtractor
    {
        public static void ExtractSmart(string zipPath, string destination)
        {
            if (!File.Exists(zipPath) || !Directory.Exists(destination))
                return;

            using FileStream zipFileStream = File.OpenRead(zipPath);
            using ZipArchive archive = new ZipArchive(zipFileStream, ZipArchiveMode.Read, leaveOpen: true);
            ExtractFromZip(archive, destination);
        }

        private static void ExtractFromZip(ZipArchive archive, string destination, bool checkOnSingleArch = true)
        {
            if (checkOnSingleArch && archive.Entries.Count == 1 && Path.GetExtension(archive.Entries[0].Name).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            {
                using var ms = new MemoryStream();
                using (var entryStream = archive.Entries[0].Open())
                    entryStream.CopyTo(ms);

                ms.Position = 0;
                using var nestedArchive = new ZipArchive(ms, ZipArchiveMode.Read);
                ExtractFromZip(nestedArchive, destination, false);
                return;
            }

            if (CheckOnSingleDirectory(archive, out var rootDirectoryName))
            {
                var directoryEntry = rootDirectoryName;

                foreach (var entry in archive.Entries)
                {
                    if (entry.FullName.StartsWith(directoryEntry))
                    {
                        string entryTargetPath = Path.Combine(destination, entry.FullName.Substring(directoryEntry.Length + 1));
                        string entryDirectoryPath = Path.GetDirectoryName(entryTargetPath);

                        if (!string.IsNullOrEmpty(entryDirectoryPath) && !Directory.Exists(entryDirectoryPath))
                        {
                            Directory.CreateDirectory(entryDirectoryPath);
                        }

                        if (entry.Length > 0)
                        {
                            entry.ExtractToFile(entryTargetPath, true);
                        }
                    }
                }
                return;
            }

            archive.ExtractToDirectory(destination);

        }

        private static bool CheckOnSingleDirectory(ZipArchive archive, out string rootDirectoryName)
        {

            rootDirectoryName = null;
            bool allFilesUnderRoot = true;

            var entries = archive.Entries.Where(e => !string.IsNullOrEmpty(e.FullName)).ToList();

            if (entries.Count == 0)
            {
                return false; // Empty archive
            }

            // Check if all entries are files within a single directory

            foreach (var entry in entries)
            {
                string[] pathParts = entry.FullName.Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (pathParts.Length == 0)
                {
                    //Хрен его знает что это за содержимое с именем в виде пустой строки
                    allFilesUnderRoot = false;
                    break;
                }

                if (pathParts.Length == 1) // File directly in root
                {
                    if (!string.IsNullOrEmpty(entry.Name))
                    {
                        //файл в корне
                        allFilesUnderRoot = false;
                        break;
                    }
                    if (rootDirectoryName == null)
                    {
                        rootDirectoryName = pathParts[0];
                    }
                    else if (rootDirectoryName != pathParts[0])
                    {
                        // второй каталог  вкорне
                        allFilesUnderRoot = false;
                        break;
                    }
                }
                else if (pathParts.Length > 1) // File is inside a subdirectory
                {
                    if (rootDirectoryName == null)
                    {
                        rootDirectoryName = pathParts[0];
                    }
                    else if (pathParts[0] != rootDirectoryName)
                    {
                        //файл из другоуго каталога
                        allFilesUnderRoot = false;
                        break;
                    }
                }
            }
            return allFilesUnderRoot;
        }
    }
}
