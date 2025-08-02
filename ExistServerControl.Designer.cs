namespace DeployingServers.Objects
{
    partial class ExistServerControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lNameServer = new Label();
            lType = new Label();
            lPath = new Label();
            tbName = new TextBox();
            textBox2 = new TextBox();
            btSelectDir = new Button();
            btSave = new Button();
            btDel = new Button();
            btOptions = new Button();
            btUpdate = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            btStartStop = new Button();
            openFileDialog1 = new OpenFileDialog();
            lStatus = new Label();
            lVersion = new Label();
            SuspendLayout();
            // 
            // lNameServer
            // 
            lNameServer.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lNameServer.Location = new Point(14, 9);
            lNameServer.Name = "lNameServer";
            lNameServer.Size = new Size(114, 23);
            lNameServer.TabIndex = 0;
            lNameServer.Text = "Наименование";
            lNameServer.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lType
            // 
            lType.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lType.Location = new Point(378, 12);
            lType.Name = "lType";
            lType.Size = new Size(114, 23);
            lType.TabIndex = 1;
            lType.Text = "Тип";
            lType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lPath
            // 
            lPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lPath.Location = new Point(14, 38);
            lPath.Name = "lPath";
            lPath.Size = new Size(114, 23);
            lPath.TabIndex = 2;
            lPath.Text = "Путь";
            lPath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbName
            // 
            tbName.Location = new Point(121, 9);
            tbName.Name = "tbName";
            tbName.Size = new Size(236, 23);
            tbName.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(121, 38);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(453, 23);
            textBox2.TabIndex = 5;
            // 
            // btSelectDir
            // 
            btSelectDir.Location = new Point(571, 38);
            btSelectDir.Name = "btSelectDir";
            btSelectDir.Size = new Size(24, 23);
            btSelectDir.TabIndex = 6;
            btSelectDir.Text = "...";
            btSelectDir.UseVisualStyleBackColor = true;
            btSelectDir.Click += btSelectDir_Click;
            // 
            // btSave
            // 
            btSave.Location = new Point(520, 87);
            btSave.Name = "btSave";
            btSave.Size = new Size(90, 23);
            btSave.TabIndex = 7;
            btSave.Text = "Сохранить";
            btSave.UseVisualStyleBackColor = true;
            btSave.Click += btSave_Click;
            // 
            // btDel
            // 
            btDel.Location = new Point(421, 87);
            btDel.Name = "btDel";
            btDel.Size = new Size(90, 23);
            btDel.TabIndex = 8;
            btDel.Text = "Удалить";
            btDel.UseVisualStyleBackColor = true;
            btDel.Click += btDel_Click;
            // 
            // btOptions
            // 
            btOptions.Location = new Point(325, 87);
            btOptions.Name = "btOptions";
            btOptions.Size = new Size(90, 23);
            btOptions.TabIndex = 9;
            btOptions.Text = "Настройки";
            btOptions.UseVisualStyleBackColor = true;
            btOptions.Click += btOptions_Click;
            // 
            // btUpdate
            // 
            btUpdate.Location = new Point(229, 87);
            btUpdate.Name = "btUpdate";
            btUpdate.Size = new Size(90, 23);
            btUpdate.TabIndex = 10;
            btUpdate.Text = "Обновить";
            btUpdate.UseVisualStyleBackColor = true;
            btUpdate.Click += btUpdate_Click;
            // 
            // btStartStop
            // 
            btStartStop.Location = new Point(133, 87);
            btStartStop.Name = "btStartStop";
            btStartStop.Size = new Size(90, 23);
            btStartStop.TabIndex = 11;
            btStartStop.Text = "Запустить";
            btStartStop.UseVisualStyleBackColor = true;
            btStartStop.Click += btStartStop_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "zip-Архив (*.zip)|*.zip";
            // 
            // lStatus
            // 
            lStatus.AutoSize = true;
            lStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lStatus.ForeColor = Color.White;
            lStatus.Location = new Point(14, 91);
            lStatus.Name = "lStatus";
            lStatus.Size = new Size(28, 15);
            lStatus.TabIndex = 12;
            lStatus.Text = "Тип";
            lStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lVersion
            // 
            lVersion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lVersion.Location = new Point(496, 12);
            lVersion.Name = "lVersion";
            lVersion.Size = new Size(114, 23);
            lVersion.TabIndex = 13;
            lVersion.Text = "Версия";
            lVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ExistServerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lVersion);
            Controls.Add(lStatus);
            Controls.Add(btStartStop);
            Controls.Add(btUpdate);
            Controls.Add(btOptions);
            Controls.Add(btDel);
            Controls.Add(btSave);
            Controls.Add(btSelectDir);
            Controls.Add(textBox2);
            Controls.Add(tbName);
            Controls.Add(lPath);
            Controls.Add(lType);
            Controls.Add(lNameServer);
            Name = "ExistServerControl";
            Size = new Size(620, 122);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lNameServer;
        private Label lType;
        private Label lPath;
        private TextBox tbName;
        private TextBox textBox2;
        private Button btSelectDir;
        private Button btSave;
        private Button btDel;
        private Button btOptions;
        private Button btUpdate;
        private FolderBrowserDialog folderBrowserDialog1;
        private Button btStartStop;
        private OpenFileDialog openFileDialog1;
        private Label lStatus;
        private Label lVersion;
    }
}