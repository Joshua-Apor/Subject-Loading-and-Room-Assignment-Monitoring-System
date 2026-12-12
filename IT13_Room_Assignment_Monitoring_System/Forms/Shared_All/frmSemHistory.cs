using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSemHistory : UserControl
    {
        private class AcademicTermItem
        {
            public int TermID { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
            public bool IsAvailable { get; set; }
        }

        private const int Columns = 3, CardGap = 16, MaxCardWidth = 265;
        private readonly List<AcademicTermItem> _allTerms = new List<AcademicTermItem>();
        private FlowLayoutPanel _flowCards;
        private readonly string _connStr = "Server=127.0.0.1;Database=db_subject_loading;Uid=root;Pwd=;Pooling=true;";

        public frmSemHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            InitLayout();
            VisibleChanged += (s, e) => { if (Visible) LoadTermsFromDatabase(); };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbSems.SelectedIndexChanged += (s, e) => ApplyFilters();
            btnAddAcadTerm.Click += btnAddAcadTerm_Click;

            LoadTermsFromDatabase();
        }

        private void InitLayout()
        {
            BackColor = Color.FromArgb(244, 247, 245);
            Padding = new Padding(24);
            cardStat1.Visible = false;

            groupBox1.Dock = DockStyle.None;
            groupBox1.SetBounds(24, 24, ClientSize.Width - 48, groupBox1.Height);
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            int top = groupBox1.Bottom + 18;
            _flowCards = new FlowLayoutPanel
            {
                Location = new Point(24, top),
                Size = new Size(ClientSize.Width - 48, ClientSize.Height - top - 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            _flowCards.SizeChanged += (s, e) => ResizeCards();
            Controls.Add(_flowCards);
        }

        private int CardWidth() =>
            Math.Max(210, Math.Min(MaxCardWidth, (_flowCards.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8 - CardGap * (Columns - 1)) / Columns));

        private void ResizeCards()
        {
            int w = CardWidth();
            foreach (Panel card in _flowCards.Controls.OfType<Panel>())
                card.Width = w;
        }

        public void LoadTermsFromDatabase()
        {
            _allTerms.Clear();
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT termID, school_year, semester, is_available FROM acad_term ORDER BY is_available DESC, school_year DESC, termID DESC;", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _allTerms.Add(new AcademicTermItem
                            {
                                TermID = r.GetInt32("termID"),
                                SchoolYear = r.GetString("school_year"),
                                Semester = r.GetString("semester"),
                                IsAvailable = r.GetInt32("is_available") == 1
                            });
                        }
                    }
                }

                string prev = cmbSems.SelectedItem?.ToString();
                cmbSems.Items.Clear();
                cmbSems.Items.Add("All Semesters");
                cmbSems.Items.AddRange(_allTerms.Select(t => t.Semester).Distinct().ToArray());
                cmbSems.SelectedItem = prev != null && cmbSems.Items.Contains(prev) ? prev : "All Semesters";

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load academic terms:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            string q = txtSearch.Text.Trim().ToLower();
            string sem = cmbSems.SelectedItem?.ToString() ?? "All Semesters";

            var filtered = _allTerms.Where(t =>
                (string.IsNullOrEmpty(q) || t.SchoolYear.ToLower().Contains(q) || t.Semester.ToLower().Contains(q)) &&
                (sem == "All Semesters" || t.Semester == sem)).ToList();

            _flowCards.SuspendLayout();
            foreach (Control c in _flowCards.Controls) c.Dispose();
            _flowCards.Controls.Clear();

            if (filtered.Count == 0)
            {
                _flowCards.Controls.Add(new Label { Text = "No academic terms found.", Font = new Font("Segoe UI", 11F, FontStyle.Italic), ForeColor = Color.Gray, AutoSize = true, Margin = new Padding(12) });
            }
            else
            {
                int w = CardWidth();
                for (int i = 0; i < filtered.Count; i++)
                    _flowCards.Controls.Add(CloneTemplateCard(filtered[i], w, (i + 1) % Columns == 0 ? 0 : CardGap));
            }
            _flowCards.ResumeLayout();
        }

        // Clones the layout/styles from your Designer's cardStat1 directly
        private Panel CloneTemplateCard(AcademicTermItem term, int width, int rightMargin)
        {
            var card = new Panel
            {
                Size = new Size(width, cardStat1.Height),
                Margin = new Padding(0, 0, rightMargin, CardGap),
                BackColor = cardStat1.BackColor,
                BorderStyle = cardStat1.BorderStyle
            };

            card.Controls.Add(new Panel { Dock = DockStyle.Top, Height = barStat1.Height, BackColor = term.IsAvailable ? Theme.Primary : Theme.Accent });
            card.Controls.Add(new Label { Text = term.SchoolYear, Font = lblYear.Font, ForeColor = lblYear.ForeColor, Location = lblYear.Location, Size = lblYear.Size, Anchor = lblYear.Anchor, AutoEllipsis = true });
            card.Controls.Add(new Label { Text = term.Semester, Font = lblSemester.Font, ForeColor = lblSemester.ForeColor, Location = lblSemester.Location, AutoSize = true });
            card.Controls.Add(new Label { Text = term.IsAvailable ? "Active (Current)" : "Archived", Font = lblStatus.Font, ForeColor = term.IsAvailable ? Theme.Primary : Theme.TextSecondary, Location = lblStatus.Location, AutoSize = true });

            var btn = new Button
            {
                Text = btnView.Text,
                Font = btnView.Font,
                ForeColor = btnView.ForeColor,
                BackColor = btnView.BackColor,
                FlatStyle = FlatStyle.Flat,
                Size = btnView.Size,
                Location = new Point(width - btnView.Width - 14, cardStat1.Height - btnView.Height - 12),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => OpenTermDetails(term);
            card.Controls.Add(btn);

            return card;
        }

        private void OpenTermDetails(AcademicTermItem term)
        {
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    string sql = @"SELECT (SELECT COUNT(*) FROM subject_offer WHERE termID = @tid),
                                          (SELECT COUNT(*) FROM faculty_load fl INNER JOIN subject_offer so ON fl.offerID = so.offerID WHERE so.termID = @tid);";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tid", term.TermID);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                                MessageBox.Show($"Academic Year: {term.SchoolYear}\nSemester: {term.Semester}\nStatus: {(term.IsAvailable ? "Active (Current)" : "Archived")}\n\nSubject Offerings: {r.GetInt32(0)}\nFaculty Load Assignments: {r.GetInt32(1)}", $"{term.SchoolYear} - {term.Semester}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading term details:\n" + ex.Message); }
        }

        private void btnAddAcadTerm_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Add Academic Term", new (string, string, string[])[]
            {
                ("School Year", "", null),
                ("Semester", "1st Semester", new[] { "1st Semester", "2nd Semester", "Summer" }),
                ("Set as Current Active Term?", "Yes", new[] { "Yes", "No" })
            }))
            {
                dlg.SetPlaceholder("School Year", "e.g. 2026-2027");
                dlg.SetValidator(v => string.IsNullOrWhiteSpace(v["School Year"]) ? "Please enter a valid School Year (e.g. 2026-2027)." : null);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                bool makeActive = dlg.Values["Set as Current Active Term?"] == "Yes";
                try
                {
                    using (var conn = new MySqlConnection(_connStr))
                    {
                        conn.Open();
                        if (makeActive)
                            new MySqlCommand("UPDATE acad_term SET is_available = 0;", conn).ExecuteNonQuery();

                        using (var cmd = new MySqlCommand("INSERT INTO acad_term (school_year, semester, is_available) VALUES (@sy, @sem, @avail);", conn))
                        {
                            cmd.Parameters.AddWithValue("@sy", dlg.Values["School Year"]);
                            cmd.Parameters.AddWithValue("@sem", dlg.Values["Semester"]);
                            cmd.Parameters.AddWithValue("@avail", makeActive ? 1 : 0);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadTermsFromDatabase();
                }
                catch (Exception ex) { MessageBox.Show("Failed to save academic term:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}