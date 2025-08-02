using DeployingServers.Objects.Attributes;
using DeployingServers.Objects.Enums;
using DeployingServers.Objects.ServersParams;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeployingServers.Objects
{
    public partial class ExistServerControl : UserControl
    {
        private ServerParam server;

        public event EventHandler<ServerParam>? ServerSaved;
        public event EventHandler<Guid>? ServerDeleted;

        public ExistServerControl(ServerParam _server)
        {
            InitializeComponent();
            server = _server;
            server.ProcessChanged += Server_ProcessChanged;
            UpdateUI();
        }

        private void Server_ProcessChanged(object? sender, System.Diagnostics.Process? e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Server_ProcessChanged(sender, e)));
                return;
            }

            UpdateUI();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (RegistryStorage.SaveServer(server))
                ServerSaved?.Invoke(this, server);
            UpdateUI();
        }

        private void btDel_Click(object sender, EventArgs e)
        {
            if (RegistryStorage.DeleteServer(server.Id))
            {
                ServerDeleted?.Invoke(this, server.Id);
                this.Dispose();
            }
        }

        private void UpdateUI()
        {
            tbName.Text = server.Name;
            textBox2.Text = server.ServerPath;
            lType.Text = server.ServerType.ToString();
            if (server.FileVersionInfo != null)
                lVersion.Text = server.FileVersionInfo.ProductVersion;
            else
                lVersion.Text = "";
            if (server.Process != null)
            {
                lStatus.Text = "ON";
                lStatus.ForeColor = Color.White;
                lStatus.BackColor = Color.Green;
                btStartStop.Visible = true;
                btStartStop.Text = "Стоп";
            }
            else if (server.ServerType != ServerType.Unknown)
            {
                lStatus.Text = "OFF";
                lStatus.ForeColor = Color.White;
                lStatus.BackColor = Color.Red;
                btStartStop.Visible = true;
                btStartStop.Text = "Старт";
            }
            else
            {
                lStatus.Text = "";
                lStatus.ForeColor = SystemColors.ControlText;
                btStartStop.Text = "";
                btStartStop.Visible = false;
            }
            btDel.Text = server.Id == Guid.Empty ? "Отмена" : "Удалить";
            btSave.Enabled = !string.IsNullOrWhiteSpace(server.ServerPath);
            if (Directory.Exists(server.ServerPath))
            {
                btUpdate.Enabled = true;
                if (server.ServerConfig != null)
                {
                    btUpdate.Text = "Обновить";
                    btOptions.Enabled = true;
                }
                else
                {
                    btUpdate.Text = "Развернуть";
                    btOptions.Enabled = false;
                }
            }
            else
            {
                btUpdate.Text = "Развернуть";
                btUpdate.Enabled = false;
                btOptions.Enabled = false;
            }
        }

        private void btSelectDir_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                server.ServerPath = folderBrowserDialog1.SelectedPath;
            UpdateUI();
        }

        private void btOptions_Click(object sender, EventArgs e)
        {
            if (server.ServerConfig == null)
                return;
            var configType = server.ServerConfig.GetType();
            var dialog = new EditConfigFormDialog(server.ServerConfig);

            var result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                try
                {
                    server.ServerConfig.Save();
                    MessageBox.Show($"Настройки сохранены!{(server.ServerConfig.NeedRestart && server.Process != null ? "\r\nДля их применения необходимо перезапустить сервер" : "")}", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btStartStop_Click(object sender, EventArgs e)
        {
            if (server?.Process != null)
                server.Process.Kill();
            else if (server.ServerConfig != null && server.ServerType != ServerType.Unknown)
            {
                var exePath = Path.Combine(server.ServerPath, server.ExeFileName);

                if (File.Exists(exePath) && Path.GetExtension(exePath) == ".exe")
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = exePath,
                        WorkingDirectory = Path.GetDirectoryName(exePath),
                    };
                    Process.Start(startInfo);
                }
            }
            UpdateUI();
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(server.ServerPath))
                    throw new Exception($"Каталог \"{server.ServerPath}\" не существует");
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    var fileNameArch = openFileDialog1.FileName;
                    if (!ServerTypeResolver.TryGetProjectTypeFromZip(fileNameArch, out var serverType) || serverType == ServerType.Unknown)
                        throw new Exception("Тип сервера в архиве не определен");

                    if (server.ServerConfig == null && server.ServerType == ServerType.Unknown)
                    {
                        var existfiles = Directory.GetFiles(server.ServerPath);
                        var existDir = Directory.GetDirectories(server.ServerPath);
                        if (existfiles.Count() > 0 || existDir.Count() > 0)
                        {
                            if (MessageBox.Show("Все файлы и подкатаоги в целевом каталоге будут удалены. Подтверждаете?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                                throw new Exception($"Каталог \"{server.ServerPath}\" не пустой");
                            foreach (var file in existfiles)
                                File.Delete(file);
                            foreach (var subDir in existDir)
                                Directory.Delete(subDir, recursive: true);
                        }
                        ZipExtractor.ExtractSmart(fileNameArch, server.ServerPath);
                        server.RefreshTypeAndConfig();
                        if (server.Id == Guid.Empty)
                            btSave_Click(null, null);
                        else
                            UpdateUI();
                        btOptions_Click(null, null);
                    }
                    else
                    {

                        if (serverType != server.ServerType)
                            throw new Exception("Тип сервера в архиве не совпадает с типом сервера в каталоге");
                        if (server.Process != null)
                        {
                            if (MessageBox.Show("Сервер запущен. Остановить для обновления?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                                throw new Exception("Обновление отменено");
                            btStartStop_Click(null, null);
                            Thread.Sleep(500);
                            if (server.Process != null)
                                throw new Exception("Не удалось останвить сервер. Обновление отменено");
                        }

                        server.BackupServer(out var backupPath);

                        ZipExtractor.ExtractSmart(fileNameArch, server.ServerPath);

                        server.ServerConfig.Save();

                        server.RestoreAdditionData(backupPath!, out var error);
                        if (error != null)
                        {
                            error.Insert(0, "При воостановлении конфигурации из бэкапа возникли ошибки:");
                            error.Add("Необходимо восстановить вручную");
                                MessageBox.Show(string.Join(Environment.NewLine, error), "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        MessageBox.Show("Обновление выполнено");
                    }
                    if (server.ServerConfig is JSONServerConfig)
                    {
                        var dev_app_settings = Path.Combine(server.ServerPath, "appsettings.Development.json");
                        if (File.Exists(dev_app_settings)) 
                            File.Delete(dev_app_settings);
                    }
                    UpdateUI();
                    if (MessageBox.Show("Запустить сервер?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        btStartStop_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
