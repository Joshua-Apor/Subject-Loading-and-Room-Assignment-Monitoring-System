using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class SampleEntryDialog : Form
    {
        private readonly Dictionary<string, Control> _inputs = new Dictionary<string, Control>();
        private readonly Dictionary<string, Label> _labels = new Dictionary<string, Label>();
        private System.Func<Dictionary<string, string>, string> _validator;
        public Dictionary<string, string> Values { get; private set; } = new Dictionary<string, string>();

        public SampleEntryDialog()
        {
            InitializeComponent();
        }

        public SampleEntryDialog(string title, (string Label, string DefaultValue, string[] Options)[] fields)
        {
            InitializeComponent();
            Text = title;
            lblHeader.Text = title;
            Height = 145 + (fields.Length * 58);

            int y = 70;
            foreach (var f in fields)
            {
                var lbl = new Label
                {
                    Text = f.Label,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Theme.TextPrimary,
                    Location = new Point(22, y),
                    AutoSize = true
                };
                Controls.Add(lbl);
                _labels[f.Label] = lbl;

                Control input;
                if (f.Options != null && f.Options.Length > 0)
                {
                    var cmb = new ComboBox
                    {
                        Location = new Point(22, y + 20),
                        Width = 380,
                        Font = new Font("Segoe UI", 9.5F),
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    cmb.Items.AddRange(f.Options);
                    if (!string.IsNullOrEmpty(f.DefaultValue) && cmb.Items.Contains(f.DefaultValue))
                        cmb.SelectedItem = f.DefaultValue;
                    else if (cmb.Items.Count > 0)
                        cmb.SelectedIndex = 0;
                    input = cmb;
                }
                else
                {
                    input = new TextBox
                    {
                        Location = new Point(22, y + 20),
                        Width = 380,
                        Font = new Font("Segoe UI", 9.5F),
                        Text = f.DefaultValue ?? ""
                    };
                }

                Controls.Add(input);
                _inputs[f.Label] = input;
                y += 58;
            }

            btnCancel.Location = new Point(192, y + 8);
            btnSave.Location = new Point(302, y + 8);

            ClientSize = new Size(ClientSize.Width, btnSave.Bottom + 24);
        }

        public void SetPlaceholder(string fieldName, string placeholder)
        {
            Control input;
            if (_inputs.TryGetValue(fieldName, out input) && input is TextBox)
                PlaceholderHelper.Apply((TextBox)input, placeholder);
        }

        public void SetValidator(System.Func<Dictionary<string, string>, string> validator)
        {
            _validator = validator;
        }

        public string GetInputValue(string fieldName)
        {
            Control input;
            return _inputs.TryGetValue(fieldName, out input) ? input.Text.Trim() : string.Empty;
        }

        public void SetOptions(string fieldName, string[] options)
        {
            Control input;
            if (!_inputs.TryGetValue(fieldName, out input) || !(input is ComboBox))
                return;

            ComboBox comboBox = (ComboBox)input;
            comboBox.BeginUpdate();
            comboBox.Items.Clear();
            if (options != null && options.Length > 0)
            {
                comboBox.Items.AddRange(options);
                comboBox.SelectedIndex = 0;
            }
            else
            {
                comboBox.SelectedIndex = -1;
            }
            comboBox.EndUpdate();
        }

        public void SetSelectionChangedHandler(string fieldName, System.EventHandler handler)
        {
            Control input;
            if (_inputs.TryGetValue(fieldName, out input) && input is ComboBox)
                ((ComboBox)input).SelectedIndexChanged += handler;
        }

        public void SetDropDownHandler(string fieldName, System.EventHandler handler)
        {
            Control input;
            if (_inputs.TryGetValue(fieldName, out input) && input is ComboBox)
                ((ComboBox)input).DropDown += handler;
        }

        public void SetSelectionButton(string fieldName, string buttonText, System.EventHandler handler)
        {
            Control input;
            if (!_inputs.TryGetValue(fieldName, out input) || !(input is TextBox))
                return;

            TextBox textBox = (TextBox)input;
            textBox.ReadOnly = true;
            textBox.Cursor = Cursors.Hand;
            textBox.Width = 380;
            textBox.Click += handler;

            Button button = new Button
            {
                Text = buttonText,
                Location = new Point(textBox.Right + 8, textBox.Top - 1),
                Size = new Size(110, textBox.Height + 2),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(22, 101, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += handler;
            Controls.Add(button);
        }

        public void SetSelectionClickHandler(string fieldName, System.EventHandler handler)
        {
            Control input;
            if (!_inputs.TryGetValue(fieldName, out input) || !(input is TextBox))
                return;

            TextBox textBox = (TextBox)input;
            textBox.ReadOnly = true;
            textBox.Cursor = Cursors.Hand;
            textBox.Click += handler;
        }

        public void SetInputText(string fieldName, string value)
        {
            Control input;
            if (_inputs.TryGetValue(fieldName, out input))
                input.Text = value ?? string.Empty;
        }

        public void BindRoleDepartmentToggle(string roleFieldLabel, string departmentFieldLabel)
        {
            if (!_inputs.TryGetValue(roleFieldLabel, out Control roleCtrl) || !(roleCtrl is ComboBox roleCombo))
                return;

            if (!_labels.TryGetValue(departmentFieldLabel, out Label deptLbl) ||
                !_inputs.TryGetValue(departmentFieldLabel, out Control deptInput))
                return;

            const int rowStep = 58;
            bool isHidden = false;

            void UpdateLayout()
            {
                bool isAdmin = string.Equals(
                    roleCombo.SelectedItem?.ToString(),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase);

                if (isAdmin == isHidden) return;
                isHidden = isAdmin;

                int deptTop = deptLbl.Top;
                int delta = isAdmin ? -rowStep : rowStep;

                deptLbl.Visible = !isAdmin;
                deptInput.Visible = !isAdmin;

                foreach (var kv in _labels)
                {
                    if (kv.Key != departmentFieldLabel && kv.Value.Top > deptTop)
                        kv.Value.Top += delta;
                }

                foreach (var kv in _inputs)
                {
                    if (kv.Key != departmentFieldLabel && kv.Value.Top > deptTop)
                        kv.Value.Top += delta;
                }

                btnCancel.Top += delta;
                btnSave.Top += delta;
                ClientSize = new Size(ClientSize.Width, btnSave.Bottom + 24);
            }

            roleCombo.SelectedIndexChanged += (s, e) => UpdateLayout();
            UpdateLayout();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            var values = new Dictionary<string, string>();
            foreach (var kv in _inputs)
                values[kv.Key] = kv.Value.Text.Trim();

            if (_validator != null)
            {
                string validationMessage = _validator(values);
                if (!string.IsNullOrEmpty(validationMessage))
                {
                    MessageBox.Show(
                        this,
                        validationMessage,
                        Text,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            Values = values;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
