using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucFacultyLoading : UserControl
    {
        private readonly FacultyLoadingContext _facultyContext =
            new FacultyLoadingContext();

        private readonly SubjectOfferingContext _offeringContext =
            new SubjectOfferingContext();

        private int _currentSemID;
        private TextBox _txtSearch;
        private ComboBox _departmentFilter;

        public ucFacultyLoading()
        {
            InitializeComponent();

            lblInfo.Visible = false;
            _txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(0, 7),
                Size = new Size(230, 24),
                Name = "txtFacultySearch"
            };
            PlaceholderHelper.Apply(_txtSearch, "Search faculty, subjects, or status...");

            _departmentFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(240, 6),
                Size = new Size(240, 25),
                Name = "cmbFacultyDepartment"
            };

            _departmentFilter.Items.Add("All Departments");
            foreach (string department in _facultyContext.GetDepartmentNames())
                _departmentFilter.Items.Add(department);
            _departmentFilter.SelectedIndex = 0;

            _txtSearch.TextChanged += (s, e) => ApplyFacultyFilters();
            _departmentFilter.SelectedIndexChanged += (s, e) => ApplyFacultyFilters();
            pnlToolbar.Controls.Add(_txtSearch);
            pnlToolbar.Controls.Add(_departmentFilter);
            _txtSearch.BringToFront();
            _departmentFilter.BringToFront();

            dgvFacultyLoad.SelectionChanged += (s, e) => UpdateViewButtonState();
            dgvFacultyLoad.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedFacultySchedule(); };
            VisibleChanged += (s, e) => { if (Visible) LoadFacultyLoading(false); };
            LoadFacultyLoading();
        }

        private void UpdateViewButtonState()
        {
            bool hasSelection = dgvFacultyLoad.SelectedRows.Count > 0 && dgvFacultyLoad.SelectedRows[0].Tag != null;
            btnViewSchedule.Enabled = hasSelection;
            btnViewSchedule.BackColor = hasSelection ? Theme.Primary : Color.FromArgb(229, 233, 231);
            btnViewSchedule.ForeColor = hasSelection ? Color.White : Theme.TextSecondary;
            btnViewSchedule.Cursor = hasSelection ? Cursors.Hand : Cursors.Default;

            bool canModify = !SessionManager.IsViewingHistoricalSemester;
            btnAssignSubject.Enabled = canModify && _currentSemID > 0;
            btnMaxUnits.Enabled = canModify;
        }

        private void btnViewSchedule_Click(object sender, EventArgs e)
        {
            OpenSelectedFacultySchedule();
        }

        private void OpenSelectedFacultySchedule()
        {
            if (dgvFacultyLoad.SelectedRows.Count == 0 || dgvFacultyLoad.SelectedRows[0].Tag == null)
            {
                MessageBox.Show(this, "Select a faculty member from the list first.",
                    "Select Faculty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvFacultyLoad.SelectedRows[0];
            int userProfileID = Convert.ToInt32(row.Tag);
            string facultyName = Convert.ToString(row.Cells["colFaculty"].Value);
            string departmentName = Convert.ToString(row.Cells["colDept"].Value);

            // Past semesters stay read-only: no "Assign Subject" option.
            Func<IWin32Window, string, TimeSpan, TimeSpan, bool> assignAtSlot = null;

            if (!SessionManager.IsViewingHistoricalSemester && _currentSemID > 0)
            {
                assignAtSlot = (calendar, day, start, end) => AssignSubjectAtSlot(
                    calendar, userProfileID, facultyName, departmentName, day, start, end);
            }

            ScheduleCalendarDialog.ShowForFaculty(
                FindForm(),
                userProfileID,
                facultyName,
                departmentName,
                _currentSemID,
                assignAtSlot);
        }

        private bool AssignSubjectAtSlot(IWin32Window owner, int userProfileID,
            string facultyName, string facultyDepartment,
            string day, TimeSpan start, TimeSpan end)
        {
            string slotText = day + ", " +
                DateTime.Today.Add(start).ToString("h:mm tt") + " – " +
                DateTime.Today.Add(end).ToString("h:mm tt");

            List<FacultyLoadingContext.OfferingOption> offerings =
                _facultyContext.GetAvailableOfferings(_currentSemID, day, start, end);

            if (offerings.Count == 0)
            {
                MessageBox.Show(owner, "There are no unassigned subject offerings scheduled on " + slotText + ".",
                    "No Offerings Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            return PickAndAssign(owner, userProfileID, facultyName, offerings,
                "Assigning to: " + facultyName + " | Department: " + facultyDepartment +
                "\nTime slot: " + slotText);
        }

        private void LoadFacultyLoading(bool showMissingSemesterNotice = true)
        {
            List<SubjectOfferingContext.AcademicSemester> semesters =
                _offeringContext.GetAvailableSemesters();

            if (semesters.Count == 0)
            {
                _currentSemID = 0;
                dgvFacultyLoad.Rows.Clear();
                UpdateViewButtonState();

                if (showMissingSemesterNotice)
                {
                    MessageBox.Show(
                        "There is no available academic semester. Please configure an available academic semester first.",
                        "No Available Academic Semester",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                return;
            }

            _currentSemID = semesters[0].SemID;
            LoadFacultyLoads();
        }

        private void LoadFacultyLoads()
        {
            if (_currentSemID <= 0)
                return;

            dgvFacultyLoad.Rows.Clear();

            List<FacultyLoadingContext.FacultyLoadRecord> records =
                _facultyContext.GetFacultyLoads(_currentSemID);

            foreach (FacultyLoadingContext.FacultyLoadRecord record in records)
            {
                int rowIndex = dgvFacultyLoad.Rows.Add(
                    record.FacultyName,
                    record.DepartmentName,
                    record.MaxUnit,
                    record.AssignedUnit,
                    record.Subjects,
                    record.Status,
                    record.TeachingHours.ToString("0.##") + " hrs"
                );

                dgvFacultyLoad.Rows[rowIndex].Tag =
                    record.UserProfileID;
            }

            ApplyFacultyFilters();
            UpdateViewButtonState();
        }

        private void ApplyFacultyFilters()
        {
            if (dgvFacultyLoad == null || _txtSearch == null || _departmentFilter == null)
                return;

            string search = _txtSearch.Text.Trim();
            string department = _departmentFilter.SelectedItem as string;
            bool allDepartments = string.IsNullOrWhiteSpace(department) || department == "All Departments";

            dgvFacultyLoad.ClearSelection();
            dgvFacultyLoad.CurrentCell = null;

            foreach (DataGridViewRow row in dgvFacultyLoad.Rows)
            {
                string rowDepartment = Convert.ToString(row.Cells["colDept"].Value);
                bool matchesDepartment = allDepartments || string.Equals(
                    rowDepartment, department, StringComparison.CurrentCultureIgnoreCase);
                bool matchesSearch = string.IsNullOrEmpty(search) || row.Cells
                    .Cast<DataGridViewCell>()
                    .Any(cell => Convert.ToString(cell.Value).IndexOf(
                        search, StringComparison.CurrentCultureIgnoreCase) >= 0);

                row.Visible = matchesDepartment && matchesSearch;
            }

            UpdateViewButtonState();
        }

        private void btnAssignSubject_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;
            if (_currentSemID <= 0)
            {
                MessageBox.Show(this, "Configure an available academic semester before assigning subjects.",
                    "No Academic Semester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvFacultyLoad.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a faculty member from the list first.",
                    "Select Faculty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int userProfileID = Convert.ToInt32(dgvFacultyLoad.SelectedRows[0].Tag);
            string facultyName = dgvFacultyLoad.SelectedRows[0].Cells["colFaculty"].Value.ToString();
            string facultyDepartment = dgvFacultyLoad.SelectedRows[0].Cells["colDept"].Value.ToString();
            List<FacultyLoadingContext.OfferingOption> offerings = _facultyContext.GetAvailableOfferings(_currentSemID);
            if (offerings.Count == 0)
            {
                MessageBox.Show("There are no unassigned subject offerings in this semester.",
                    "No Offerings Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PickAndAssign(this, userProfileID, facultyName, offerings,
                "Assigning to: " + facultyName + " | Department: " + facultyDepartment);
        }

        private bool PickAndAssign(IWin32Window owner, int userProfileID, string facultyName,
            List<FacultyLoadingContext.OfferingOption> offerings, string contextText)
        {
            FacultyLoadingContext.OfferingOption selectedOffering;
            using (var picker = new SearchableOptionDialog<FacultyLoadingContext.OfferingOption>(
                "Select Subject Offering", offerings, x => x.DisplayName,
                x => x.DepartmentName, _facultyContext.GetDepartmentNames(),
                contextText))
            {
                if (picker.ShowDialog(owner) != DialogResult.OK) return false;
                selectedOffering = picker.SelectedOption;
            }

            DialogResult confirmation = MessageBox.Show(owner,
                "Send an assignment request for " + selectedOffering.SubjectCode + " - " + selectedOffering.SubjectTitle +
                " to " + facultyName + " for " + (selectedOffering.LectureUnit + selectedOffering.LabUnit) + " units?" +
                "\n\nThe assignment becomes active only after the faculty member accepts it.",
                "Send Faculty Assignment Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes) return false;

            if (_facultyContext.AssignFacultyToOffering(userProfileID, selectedOffering.OfferID))
            {
                MessageBox.Show(owner, "The assignment request was sent to " + facultyName + ".",
                    "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFacultyLoads();
                return true;
            }
            else
            {
                MessageBox.Show(owner, "The assignment request could not be sent. Refresh the faculty loads and try again.",
                    "Request Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return false;
        }

        public sealed class SearchableOptionDialog<T> : Form
        {
            private readonly List<T> _options;
            private readonly Func<T, string> _displayText;
            private readonly Func<T, string> _departmentText;
            private readonly TextBox _searchBox;
            private readonly ComboBox _departmentFilter;
            private readonly DataGridView _results;

            public T SelectedOption { get; private set; }

            public SearchableOptionDialog(string title, List<T> options,
                Func<T, string> displayText, Func<T, string> departmentText,
                IEnumerable<string> departments, string contextText = null)
            {
                _options = options ?? new List<T>();
                _displayText = displayText;
                _departmentText = departmentText;

                Text = title;
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                BackColor = Color.White;
                Font = new Font("Segoe UI", 9.5F);
                ClientSize = new Size(700, 510);

                Label heading = new Label
                {
                    Text = title,
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(20, 38, 30),
                    Location = new Point(22, 18),
                    AutoSize = true
                };
                Controls.Add(heading);

                Label contextLabel = new Label
                {
                    Text = contextText ?? string.Empty,
                    Location = new Point(22, 50),
                    Size = new Size(656, 34),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    AutoEllipsis = true
                };
                Controls.Add(contextLabel);

                Label searchLabel = new Label
                {
                    Text = "Search",
                    Location = new Point(22, 90),
                    AutoSize = true
                };
                Controls.Add(searchLabel);

                _searchBox = new TextBox
                {
                    Location = new Point(22, 112),
                    Size = new Size(340, 30),
                    Font = new Font("Segoe UI", 10F)
                };
                _searchBox.TextChanged += (s, e) => RefreshResults();
                Controls.Add(_searchBox);

                Label departmentLabel = new Label
                {
                    Text = "Department",
                    Location = new Point(378, 90),
                    AutoSize = true
                };
                Controls.Add(departmentLabel);

                _departmentFilter = new ComboBox
                {
                    Location = new Point(378, 112),
                    Size = new Size(220, 30),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9.5F)
                };
                _departmentFilter.Items.Add("All Departments");
                foreach (string department in (departments ?? Enumerable.Empty<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.CurrentCultureIgnoreCase)
                    .OrderBy(x => x))
                {
                    _departmentFilter.Items.Add(department);
                }
                _departmentFilter.SelectedIndex = 0;
                _departmentFilter.SelectedIndexChanged += (s, e) => RefreshResults();
                Controls.Add(_departmentFilter);

                Button clearButton = new Button
                {
                    Text = "Clear",
                    Location = new Point(610, 111),
                    Size = new Size(68, 32),
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = Color.FromArgb(71, 85, 105),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                clearButton.FlatAppearance.BorderSize = 0;
                clearButton.Click += (s, e) =>
                {
                    _searchBox.Clear();
                    _departmentFilter.SelectedIndex = 0;
                    _searchBox.Focus();
                };
                Controls.Add(clearButton);

                _results = new DataGridView
                {
                    Location = new Point(22, 158),
                    Size = new Size(656, 284),
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    ColumnHeadersHeight = 36,
                    EnableHeadersVisualStyles = false
                };
                _results.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(16, 61, 44);
                _results.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                _results.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                _results.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
                _results.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
                _results.DefaultCellStyle.SelectionForeColor = Color.FromArgb(16, 61, 44);
                _results.RowTemplate.Height = 34;
                _results.Columns.Add("colOption", title == "Select Faculty Member" ? "Faculty Member" : "Subject Offering");
                _results.Columns.Add("colDepartment", "Department");
                _results.CellDoubleClick += (s, e) => AcceptSelection();
                Controls.Add(_results);

                Label resultsCount = new Label
                {
                    Name = "lblResultsCount",
                    Text = "",
                    Location = new Point(22, 450),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(100, 116, 139)
                };
                Controls.Add(resultsCount);

                Button cancelButton = new Button
                {
                    Text = "Cancel",
                    Location = new Point(438, 462),
                    Size = new Size(112, 34),
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = Color.FromArgb(51, 65, 85)
                };
                cancelButton.FlatAppearance.BorderSize = 0;
                Controls.Add(cancelButton);

                Button selectButton = new Button
                {
                    Text = "Select",
                    Location = new Point(566, 462),
                    Size = new Size(112, 34),
                    BackColor = Color.FromArgb(22, 101, 69),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                selectButton.FlatAppearance.BorderSize = 0;
                selectButton.Click += (s, e) => AcceptSelection();
                Controls.Add(selectButton);
                AcceptButton = selectButton;
                CancelButton = cancelButton;

                RefreshResults();
            }

            private void RefreshResults()
            {
                if (_results == null) return;

                string search = _searchBox.Text.Trim();
                string department = _departmentFilter.SelectedItem as string;
                bool allDepartments = string.IsNullOrEmpty(department) || department == "All Departments";
                _results.Rows.Clear();

                foreach (T option in _options)
                {
                    string optionDepartment = _departmentText(option) ?? string.Empty;
                    string display = _displayText(option) ?? string.Empty;
                    if (!allDepartments && !string.Equals(optionDepartment, department,
                        StringComparison.CurrentCultureIgnoreCase))
                        continue;
                    if (!string.IsNullOrEmpty(search) &&
                        display.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                        optionDepartment.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) < 0)
                        continue;

                    int row = _results.Rows.Add(display, optionDepartment);
                    _results.Rows[row].Tag = option;
                }

                if (_results.Rows.Count > 0)
                    _results.Rows[0].Selected = true;

                Control countLabel = Controls["lblResultsCount"];
                if (countLabel != null)
                    countLabel.Text = _results.Rows.Count + " result(s)";
            }

            private void AcceptSelection()
            {
                if (_results.SelectedRows.Count == 0)
                    return;

                SelectedOption = (T)_results.SelectedRows[0].Tag;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnMaxUnits_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;
            if (dgvFacultyLoad.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a faculty member first.",
                    "Select Faculty",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            DataGridViewRow row =
                dgvFacultyLoad.SelectedRows[0];

            if (row.Tag == null)
                return;

            int userProfileID = Convert.ToInt32(row.Tag);
            int currentMax = Convert.ToInt32(row.Cells["colMax"].Value);

            using (SampleEntryDialog dlg = new SampleEntryDialog(
                "Configure Maximum Teaching Units",
                new (string Label, string DefaultValue, string[] Options)[]
                {
                    ("Maximum Teaching Units", currentMax.ToString(), null)
                }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                int newMax;

                if (!int.TryParse(
                    dlg.Values["Maximum Teaching Units"],
                    out newMax) || newMax <= 0)
                {
                    MessageBox.Show(
                        "Please enter a valid positive number.",
                        "Invalid Maximum Units",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (_facultyContext.UpdateMaximumUnits(
                    userProfileID, newMax))
                {
                    MessageBox.Show(
                        "Maximum teaching units updated successfully.",
                        "Update Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadFacultyLoads();
                }
                else
                {
                    MessageBox.Show(this, "Maximum teaching units could not be updated. Refresh the faculty loads and try again.",
                        "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
