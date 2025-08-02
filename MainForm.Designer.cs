namespace DeployingServers
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            openFileDialog = new OpenFileDialog();
            folderBrowserDialog = new FolderBrowserDialog();
            menuStrip1 = new MenuStrip();
            menuItem_AddServer = new ToolStripMenuItem();
            menuItemFindByProcess = new ToolStripMenuItem();
            panelServers = new FlowLayoutPanel();
            menuItemCheckOptions = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialog
            // 
            openFileDialog.DefaultExt = "zip";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuItem_AddServer, menuItemFindByProcess, menuItemCheckOptions });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(644, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuItem_AddServer
            // 
            menuItem_AddServer.Name = "menuItem_AddServer";
            menuItem_AddServer.Size = new Size(112, 20);
            menuItem_AddServer.Text = "Добавить сервер";
            menuItem_AddServer.Click += menuItem_AddServer_Click;
            // 
            // menuItemFindByProcess
            // 
            menuItemFindByProcess.Name = "menuItemFindByProcess";
            menuItemFindByProcess.Size = new Size(128, 20);
            menuItemFindByProcess.Text = "Поиск работающих";
            menuItemFindByProcess.Click += menuItemFindByProcess_Click;
            // 
            // panelServers
            // 
            panelServers.AutoScroll = true;
            panelServers.Dock = DockStyle.Fill;
            panelServers.Location = new Point(0, 24);
            panelServers.Name = "panelServers";
            panelServers.Size = new Size(644, 441);
            panelServers.TabIndex = 1;
            // 
            // menuItemCheckOptions
            // 
            menuItemCheckOptions.Name = "menuItemCheckOptions";
            menuItemCheckOptions.Size = new Size(140, 20);
            menuItemCheckOptions.Text = "Проверить настройки";
            menuItemCheckOptions.Click += menuItemCheckOptions_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(644, 465);
            Controls.Add(panelServers);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximumSize = new Size(660, 1000);
            Name = "MainForm";
            Text = "Мониторинг серверов Интегро";
            FormClosing += MainForm_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private OpenFileDialog openFileDialog;
        private FolderBrowserDialog folderBrowserDialog;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuItem_AddServer;
        private ToolStripMenuItem menuItemFindByProcess;
        private FlowLayoutPanel panelServers;
        private ToolStripMenuItem menuItemCheckOptions;
    }
}
