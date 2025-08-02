using DeployingServers.Objects;
using DeployingServers.Objects.Enums;
using DeployingServers.Objects.ServersParams;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Reflection;
using System.Security.Principal;
using System.Windows.Forms;

namespace DeployingServers
{
    public partial class MainForm : Form
    {

        private List<ServerParam> existServers = [];
        private ManagementEventWatcher watcher;
        public MainForm()
        {
            InitializeComponent();
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
                {
                    MessageBox.Show("Приложение нужно запускать с правами Администратора", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                }
            }
            existServers = RegistryStorage.GetAllServers();
            foreach (var server in existServers)
            {
                var control = new ExistServerControl(server);
                panelServers.Controls.Add(control);
                control.ServerSaved += ServerControl_ServerSaved;
                control.ServerDeleted += ServerControl_ServerDeleted;
            }
            menuItemFindByProcess_Click(null, null);
            var query = new WqlEventQuery("SELECT * FROM Win32_ProcessStartTrace");

            watcher = new ManagementEventWatcher(query);
            watcher.EventArrived += (sender, args) =>
            {
                string name = args.NewEvent["ProcessName"]?.ToString();
                uint pid = (uint)args.NewEvent["ProcessID"];
                try
                {
                    var proc = Process.GetProcessById((int)pid);
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() => checkProcess(proc)));
                        return;
                    }
                    ;
                }
                catch
                {
                }
            };
            watcher.Start();

        }

        private void menuItem_AddServer_Click(object sender, EventArgs e)
        {
            var control = new ExistServerControl(new ServerParam());
            panelServers.Controls.Add(control);
            control.ServerSaved += ServerControl_ServerSaved;
            control.ServerDeleted += ServerControl_ServerDeleted;
        }

        private void ServerControl_ServerDeleted(object? sender, Guid e)
        {
            var server = existServers.Find(s => s.Id == e);
            if (server != null)
                existServers.Remove(server);
        }

        private void ServerControl_ServerSaved(object? sender, ServerParam e)
        {
            var server = existServers.Find(s => s.Id == e.Id);
            if (server == null)
                existServers.Add(e);
        }

        private void menuItemFindByProcess_Click(object sender, EventArgs e)
        {
            foreach (Process process in Process.GetProcesses())
            {
                try
                {
                    checkProcess(process);
                }
                catch (Exception ex)
                {
                }
            }
        }

        private void checkProcess(Process process)
        {
            string workingDirectory = System.IO.Path.GetDirectoryName(process.MainModule.FileName);
            if (workingDirectory.ToUpper().StartsWith(@"C:\WINDOWS"))
                return;
            var server = existServers.Find(s => s.ServerPath == workingDirectory);
            if (server != null)
                server.Process = process;
            else
            {
                ServerParam serverParam = new ServerParam();
                serverParam.ServerPath = workingDirectory;
                if (serverParam.ServerType != ServerType.Unknown)
                {
                    serverParam.Process = process;
                    existServers.Add(serverParam);
                    RegistryStorage.SaveServer(serverParam);
                    var control = new ExistServerControl(serverParam);
                    panelServers.Controls.Add(control);
                    control.ServerSaved += ServerControl_ServerSaved;
                    control.ServerDeleted += ServerControl_ServerDeleted;

                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (watcher != null)
                watcher.Stop();
        }

        private void menuItemCheckOptions_Click(object sender, EventArgs e)
        {
            Dictionary<string, List<string>> errors = [];
            foreach(var server in existServers.Where(s => s.ServerConfig != null))
            {
                var err = server.ServerConfig.Check(existServers.Where(s => s.ServerConfig != null && s.Id != server.Id).Select(s => s.ServerConfig));
                if (err.Count > 0)
                {
                    MessageBox.Show(string.Join(Environment.NewLine, err), server.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    errors.Add(server.Name, err);
                }
            }
            if (errors.Count == 0)
                MessageBox.Show("Настройки в порядке");
        }
    }
}
