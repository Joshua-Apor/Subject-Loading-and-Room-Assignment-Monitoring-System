using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class SampleEntryDialog : Form
    {
        private readonly Dictionary<string, Control> _inputs = new Dictionary<string, Control>();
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
                Controls.Add(new Label
                {
                    Text = f.Label,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Theme.TextPrimary,
                    Location = new Point(22, y),
                    AutoSize = true
                });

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

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            foreach (var kv in _inputs)
                Values[kv.Key] = kv.Value.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
