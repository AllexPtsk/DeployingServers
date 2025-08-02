using DeployingServers.Objects.Attributes;
using DeployingServers.Objects.ServersParams.ServersConfigs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeployingServers
{
    public partial class EditConfigFormDialog : Form
    {
        private readonly ServerConfig _config;
        private readonly Dictionary<PropertyInfo, Control> _inputMap = new();
        private int widthControlColum = 370;
        public EditConfigFormDialog(ServerConfig config)
        {
            InitializeComponent();
            _config = config;
            _layout.RowCount = 0;
            BuildForm();
            
        }

        private void BuildForm()
        {
            var props = _config.GetType().GetProperties()
                .Where(p => p.GetCustomAttribute<ConfigPathAttribute>() != null);

            foreach (var prop in props)
            {
                string labelText = prop.GetCustomAttribute<DescriptionAttribute>()?.Description ?? prop.Name;
                var label = new Label
                {
                    Text = labelText,
                    Anchor = AnchorStyles.Left | AnchorStyles.Top,
                    AutoSize = true,
                    Margin = new Padding(3, 6, 3, 6)
                };

                Control? ctrl = null;

                if (prop.PropertyType == typeof(List<string>))
                {
                    var panel = new FlowLayoutPanel
                    {
                        AutoSize = true,
                        FlowDirection = FlowDirection.TopDown,
                        WrapContents = false,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right
                    };

                    var listBox = new ListBox { Height = 80, Width = widthControlColum };

                    var list = prop.GetValue(_config) as List<string>;
                    if (list != null)
                        listBox.Items.AddRange(list.ToArray());

                    var addButton = new Button { Text = "Добавить", AutoSize = true };
                    addButton.Click += (s, e) =>
                    {
                        string input = Prompt.ShowDialog("Введите элемент", "Добавить");
                        if (!string.IsNullOrWhiteSpace(input))
                            listBox.Items.Add(input);
                    };

                    var removeButton = new Button { Text = "Удалить", AutoSize = true };
                    removeButton.Click += (s, e) =>
                    {
                        if (listBox.SelectedItem != null)
                            listBox.Items.Remove(listBox.SelectedItem);
                    };

                    var editButton = new Button { Text = "Редактировать", AutoSize = true };
                    editButton.Click += (s, e) =>
                    {
                        if (listBox.SelectedItem != null)
                        {
                            string input = Prompt.ShowDialog("Редактировать элемент", "Редактировать", listBox.SelectedItem.ToString());
                            if (!string.IsNullOrWhiteSpace(input))
                            {
                                int index = listBox.SelectedIndex;
                                listBox.Items[index] = input;
                            }
                        }
                    };

                    var buttonPanel = new FlowLayoutPanel
                    {
                        FlowDirection = FlowDirection.LeftToRight,
                        AutoSize = true
                    };
                    buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, removeButton });

                    panel.Controls.Add(listBox);
                    panel.Controls.Add(buttonPanel);

                    _inputMap[prop] = listBox;

                    ctrl = panel;
                }
                else if (prop.PropertyType == typeof(string) || prop.PropertyType == typeof(UInt16)) 
                {
                    
                    var textBox = new TextBox
                    {
                        Width = widthControlColum,
                        Text = prop.GetValue(_config)?.ToString() ?? string.Empty,
                        Anchor = AnchorStyles.Left
                    };

                    if (prop.PropertyType == typeof(UInt16))
                    {
                        textBox.KeyPress += (s, e) =>
                        {
                            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                                e.Handled = true;
                        };
                    }
                    if (prop.GetCustomAttribute<IsDirectoryAttribute>() != null)
                    {
                        var panel = new FlowLayoutPanel
                        {
                            AutoSize = true,
                            FlowDirection = FlowDirection.TopDown,
                            WrapContents = false,
                            Anchor = AnchorStyles.Left | AnchorStyles.Right
                        };

                        var addButton = new Button { Text = "Выбрать", AutoSize = true };
                        addButton.Click += (s, e) =>
                        {
                            var dialog = new FolderBrowserDialog();
                            if (Directory.Exists(textBox.Text))
                                dialog.InitialDirectory = textBox.Text;
                            if (dialog.ShowDialog(this) == DialogResult.OK)
                                textBox.Text = dialog.SelectedPath;
                        };

                        var removeButton = new Button { Text = "Очистить", AutoSize = true };
                        removeButton.Click += (s, e) =>
                        {
                            textBox.Clear();
                        };

                        var buttonPanel = new FlowLayoutPanel
                        {
                            FlowDirection = FlowDirection.LeftToRight,
                            AutoSize = true
                        };
                        buttonPanel.Controls.AddRange(new Control[] { addButton, removeButton });

                        panel.Controls.Add(textBox);
                        panel.Controls.Add(buttonPanel);

                        ctrl = panel;
                    }
                    else
                        ctrl = textBox;

                    _inputMap[prop] = textBox;
                }
                else if (prop.PropertyType == typeof(bool))
                {
                    var checkBox = new CheckBox
                    {
                        Width = widthControlColum,
                        Checked = (bool)prop.GetValue(_config),
                        Anchor = AnchorStyles.Left
                    };
                    ctrl = checkBox;
                    _inputMap[prop] = checkBox;
                }

                if (ctrl != null)
                {
                    _layout.RowCount++;
                    _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    _layout.Controls.Add(label, 0, _layout.RowCount);
                    _layout.Controls.Add(ctrl, 1, _layout.RowCount);
                }
            }
        }

        private void btOk_Click(object sender, EventArgs e)
        {
            Dictionary<PropertyInfo, object> changes = new Dictionary<PropertyInfo, object>();

            foreach (var item in _inputMap)
            {
                object? value = null;
                if (item.Value is TextBox textBox)
                    value = textBox.Text ?? "";
                else if (item.Value is ListBox listBox)
                    value = listBox.Items?.Cast<string>()?.ToList() ?? [];
                else if (item.Value is CheckBox checkBox)
                    value = checkBox.Checked;
                if (value != null)
                    changes.Add(item.Key, value);
            }

            if (_config is ServerConfig serverConfig)
                serverConfig.ApplyChanges(changes);
        }

        private class Prompt
        {
            public static string ShowDialog(string text, string caption, string defaultValue = "")
            {
                Form prompt = new Form()
                {
                    Width = 400,
                    Height = 150,
                    Text = caption,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterScreen,
                    MinimizeBox = false,
                    MaximizeBox = false
                };
                var textLabel = new Label() { Left = 10, Top = 10, Text = text, AutoSize = true };
                var textBox = new TextBox() { Left = 10, Top = 30, Width = 360, Text = defaultValue };
                var confirmation = new Button() { Text = "OK", Left = 300, Width = 70, Top = 60, DialogResult = DialogResult.OK };
                confirmation.Click += (sender, e) => { prompt.Close(); };
                prompt.Controls.AddRange(new Control[] { textLabel, textBox, confirmation });
                prompt.AcceptButton = confirmation;

                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : null;
            }
        }
    }
}
