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
        private class AcademicSemesterItem
        {
            public int SemID { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
            public bool IsAvailable { get; set; }
        }

        private const int Columns = 3, CardGap = 16, MaxCardWidth = 265;
        private readonly List<AcademicSemesterItem> _allSemesters = new List<AcademicSemesterItem>();
        private FlowLayoutPanel _flowCards;
        private readonly string _connStr = "Server=127.0.0.1;Database=db_subject_loading;Uid=root;Pwd=;Pooling=true;";

        public frmSemHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            InitLayout();
            VisibleChanged += (s, e) => { if (Visible) LoadSemestersFromDatabase(); };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbSems.SelectedIndexChanged += (s, e) => ApplyFilters();
            btnAddAcadSem.Click += btnAddAcadSem_Click;

            LoadSemestersFromDatabase();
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

        public void LoadSemestersFromDatabase()
        {
            _allSemesters.Clear();
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT semID, school_year, semester, is_available FROM acad_sem;", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _allSemesters.Add(new AcademicSemesterItem
                            {
                                SemID = r.GetInt32("semID"),
                                SchoolYear = r.GetString("school_year"),
                                Semester = r.GetString("semester"),
                                IsAvailable = r.GetInt32("is_available") == 1
                            });
                        }
                    }
                }

                _allSemesters.Sort(CompareSemesterDates);

                string prev = cmbSems.SelectedItem?.ToString();
                cmbSems.Items.Clear();
                cmbSems.Items.Add("All Semesters");
                cmbSems.Items.AddRange(_allSemesters.Select(t => t.Semester).Distinct().ToArray());
                cmbSems.SelectedItem = prev != null && cmbSems.Items.Contains(prev) ? prev : "All Semesters";

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load academic semesters:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int CompareSemesterDates(AcademicSemesterItem left, AcademicSemesterItem right)
        {
            int leftYear, leftOrder;
            int rightYear, rightOrder;
            GetSemesterDate(left, out leftYear, out leftOrder);
            GetSemesterDate(right, out rightYear, out rightOrder);

            int result = leftYear.CompareTo(rightYear);
            if (result == 0) result = leftOrder.CompareTo(rightOrder);
            if (result == 0) result = left.SemID.CompareTo(right.SemID);
            return -result;
        }

        private static void GetSemesterDate(AcademicSemesterItem item, out int year, out int order)
        {
            string semester = (item.Semester ?? string.Empty).Trim().ToLowerInvariant();
            int firstYear = ExtractYear(item.SchoolYear, false);
            int secondYear = ExtractYear(item.SchoolYear, true);

            if (semester.Contains("2nd") || semester.Contains("second"))
            {
                year = secondYear > 0 ? secondYear : firstYear;
                order = 0;
            }
            else if (semester.Contains("summer"))
            {
                year = firstYear;
                order = 1;
            }
            else
            {
                year = firstYear;
                order = 2;
            }

            if (year <= 0)
                year = item.SemID;
        }

        private static int ExtractYear(string value, bool last)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;

            var matches = System.Text.RegularExpressions.Regex.Matches(value, @"\d{4}");
            if (matches.Count == 0) return 0;

            int year;
            string text = matches[last ? matches.Count - 1 : 0].Value;
            return int.TryParse(text, out year) ? year : 0;
        }

        private void ApplyFilters()
        {
            string q = txtSearch.Text.Trim().ToLower();
            string sem = cmbSems.SelectedItem?.ToString() ?? "All Semesters";

            var filtered = _allSemesters.Where(t =>
                (string.IsNullOrEmpty(q) || t.SchoolYear.ToLower().Contains(q) || t.Semester.ToLower().Contains(q)) &&
                (sem == "All Semesters" || t.Semester == sem)).ToList();

            _flowCards.SuspendLayout();
            foreach (Control c in _flowCards.Controls) c.Dispose();
            _flowCards.Controls.Clear();

            if (filtered.Count == 0)
            {
                _flowCards.Controls.Add(new Label { Text = "No academic semesters found.", Font = new Font("Segoe UI", 11F, FontStyle.Italic), ForeColor = Color.Gray, AutoSize = true, Margin = new Padding(12) });
            }
            else
            {
                int w = CardWidth();
                for (int i = 0; i < filtered.Count; i++)
                {
                    Control card = CloneTemplateCard(filtered[i], w, (i + 1) % Columns == 0 ? 0 : CardGap);
                    _flowCards.Controls.Add(card);
                    if ((i + 1) % Columns == 0)
                        _flowCards.SetFlowBreak(card, true);
                }
            }
            _flowCards.ResumeLayout();
        }

        // Clones the layout/styles from your Designer's cardStat1 directly
        private Panel CloneTemplateCard(AcademicSemesterItem semester, int width, int rightMargin)
        {
            var card = new Panel
            {
                Size = new Size(width, cardStat1.Height),
                Margin = new Padding(0, 0, rightMargin, CardGap),
                BackColor = cardStat1.BackColor,
                BorderStyle = cardStat1.BorderStyle
            };

            card.Controls.Add(new Panel { Dock = DockStyle.Top, Height = barStat1.Height, BackColor = semester.IsAvailable ? Theme.Primary : Theme.Accent });
            card.Controls.Add(new Label { Text = semester.SchoolYear, Font = lblYear.Font, ForeColor = lblYear.ForeColor, Location = lblYear.Location, Size = lblYear.Size, Anchor = lblYear.Anchor, AutoEllipsis = true });
            card.Controls.Add(new Label { Text = semester.Semester, Font = lblSemester.Font, ForeColor = lblSemester.ForeColor, Location = lblSemester.Location, AutoSize = true });
            card.Controls.Add(new Label { Text = semester.IsAvailable ? "Active (Current)" : "Archived", Font = lblStatus.Font, ForeColor = semester.IsAvailable ? Theme.Primary : Theme.TextSecondary, Location = lblStatus.Location, AutoSize = true });

            var btn = new Button
            {
                Text = btnView.Text,
                Font = btnView.Font,
                ForeColor = btnView.ForeColor,
                BackColor = btnView.BackColor,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(68, btnView.Height),
                Location = new Point(width - 68 - 10, cardStat1.Height - btnView.Height - 12),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => ViewSemester(semester);
            card.Controls.Add(btn);

            if (SessionManager.IsAdmin() && !semester.IsAvailable)
            {
                var btnSetCurrent = new Button
                {
                    Text = "Set as Current",
                    Font = btnView.Font,
                    ForeColor = btnView.ForeColor,
                    BackColor = Theme.Primary,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(112, btnView.Height),
                    Location = new Point(btn.Left - 118, btn.Top),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Cursor = Cursors.Hand
                };
                btnSetCurrent.FlatAppearance.BorderSize = 0;
                btnSetCurrent.Click += (s, e) => SetAsCurrent(semester);
                card.Controls.Add(btnSetCurrent);
            }

            return card;
        }

        private void ViewSemester(AcademicSemesterItem semester)
        {
            string label = "AY " + semester.SchoolYear + " \u2022 " + semester.Semester;
            SessionManager.ViewAcademicSemester(semester.SemID, label, semester.IsAvailable);
        }

        private void SetAsCurrent(AcademicSemesterItem semester)
        {
            if (!SessionManager.IsAdmin()) return;

            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        using (var clear = new MySqlCommand("UPDATE acad_sem SET is_available = 0;", conn, transaction))
                            clear.ExecuteNonQuery();

                        using (var set = new MySqlCommand("UPDATE acad_sem SET is_available = 1 WHERE semID = @semID;", conn, transaction))
                        {
                            set.Parameters.AddWithValue("@semID", semester.SemID);
                            if (set.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The selected academic semester could not be made current.");
                        }

                        transaction.Commit();
                    }
                }

                semester.IsAvailable = true;
                ViewSemester(semester);
                LoadSemestersFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to set the current academic semester:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenSemesterDetails(AcademicSemesterItem semester)
        {
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    string sql = @"SELECT (SELECT COUNT(*) FROM subject_offer WHERE semID = @semID),
                                          (SELECT COUNT(*) FROM faculty_load fl INNER JOIN subject_offer so ON fl.offerID = so.offerID WHERE so.semID = @semID);";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@semID", semester.SemID);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                                MessageBox.Show($"Academic Year: {semester.SchoolYear}\nSemester: {semester.Semester}\nStatus: {(semester.IsAvailable ? "Active (Current)" : "Archived")}\n\nSubject Offerings: {r.GetInt32(0)}\nFaculty Load Assignments: {r.GetInt32(1)}", $"{semester.SchoolYear} - {semester.Semester}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading semester details:\n" + ex.Message); }
        }

        private void btnAddAcadSem_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Add Academic Semester", new (string, string, string[])[]
            {
                ("School Year", "", null),
                ("Semester", "1st Semester", new[] { "1st Semester", "2nd Semester", "Summer" }),
                ("Set as Current Active Semester?", "Yes", new[] { "Yes", "No" })
            }))
            {
                dlg.SetPlaceholder("School Year", "e.g. 2026-2027");
                dlg.SetValidator(v => string.IsNullOrWhiteSpace(v["School Year"]) ? "Please enter a valid School Year (e.g. 2026-2027)." : null);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                bool makeActive = dlg.Values["Set as Current Active Semester?"] == "Yes";
                string schoolYear = dlg.Values["School Year"].Trim();
                string semester = dlg.Values["Semester"].Trim();
                try
                {
                    using (var conn = new MySqlConnection(_connStr))
                    {
                        conn.Open();
                        using (var transaction = conn.BeginTransaction())
                        {
                            using (var check = new MySqlCommand(
                                "SELECT COUNT(*) FROM acad_sem WHERE LOWER(TRIM(school_year)) = LOWER(@sy) AND LOWER(TRIM(semester)) = LOWER(@sem);",
                                conn, transaction))
                            {
                                check.Parameters.AddWithValue("@sy", schoolYear);
                                check.Parameters.AddWithValue("@sem", semester);
                                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("That semester already exists for this academic year.",
                                        "Duplicate Academic Semester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            if (makeActive)
                            {
                                using (var clear = new MySqlCommand("UPDATE acad_sem SET is_available = 0;", conn, transaction))
                                    clear.ExecuteNonQuery();
                            }

                            using (var cmd = new MySqlCommand("INSERT INTO acad_sem (school_year, semester, is_available) VALUES (@sy, @sem, @avail);", conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@sy", schoolYear);
                                cmd.Parameters.AddWithValue("@sem", semester);
                                cmd.Parameters.AddWithValue("@avail", makeActive ? 1 : 0);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                    }
                    LoadSemestersFromDatabase();
                }
                catch (Exception ex) { MessageBox.Show("Failed to save academic semester:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
