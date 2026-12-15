
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucSubjects : UserControl
    {
        private const string CommonCoursesDepartment = "Common Courses";
        private const string PathfitDepartment = "PATHFit Department";
        private const string NstpDepartment = "NSTP Department";
        private static readonly string[] SubjectCategories =
        {
            "Program Subject", "General Education", "PATHFit", "NSTP", "Minor", "Other Common Course"
        };

        private readonly SubjectContext subjectContext = new SubjectContext();
        private Dictionary<int, string> departments = new Dictionary<int, string>();
        private List<Subject> subjectList = new List<Subject>();
        private int mixDepartmentID;

        public ucSubjects()
        {
            InitializeComponent();

            LoadDepartments();
            LoadSubjects();

            cmbDept.SelectedIndexChanged += cmbDept_SelectedIndexChanged;
        }

        private void LoadDepartments()
        {
            departments = subjectContext.GetDepartments();
            mixDepartmentID = subjectContext.GetMixDepartmentID();

            cmbDept.Items.Clear();
            cmbDept.Items.Add("All Departments");

            foreach (string department in departments.Values)
            {
                cmbDept.Items.Add(department);
            }

            cmbDept.Items.Add(CommonCoursesDepartment);

            cmbDept.SelectedIndex = 0;
        }

        private void LoadSubjects()
        {
            subjectList = subjectContext.GetAllSubjects();
            ApplyFilters();
        }

        private void DisplaySubjects(List<Subject> subjects)
        {
            dgvSubjects.Rows.Clear();

            if (!dgvSubjects.Columns.Contains("colSubjectID"))
            {
                DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
                idColumn.Name = "colSubjectID";
                idColumn.Visible = false;
                dgvSubjects.Columns.Add(idColumn);
            }

            foreach (Subject subject in subjects)
            {
                dgvSubjects.Rows.Add(
                    subject.Title,
                    subject.Description ?? string.Empty,
                    subject.TotalUnits,
                    subject.Component,
                    subject.Program,
                    subject.DepartmentName,
                    subject.Category,
                    subject.SubjectID
                );
            }
        }

        private void ApplyFilters()
        {
            string search = txtSearch.Text == "Search title or description..."
                ? ""
                : txtSearch.Text.Trim().ToLower();

            string selectedDepartment = cmbDept.SelectedItem == null
                ? "All Departments"
                : cmbDept.SelectedItem.ToString();

            List<Subject> filteredSubjects = subjectList
                .Where(subject =>
                    (string.IsNullOrEmpty(search) ||
                     (subject.Title ?? "").ToLower().Contains(search) ||
                     (subject.Description ?? "").ToLower().Contains(search)) &&
                    (selectedDepartment == "All Departments" ||
                     (subject.DepartmentName ?? string.Empty)
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Any(name => name.Trim() == selectedDepartment)))
                .ToList();

            DisplaySubjects(filteredSubjects);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search title or description...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Theme.TextPrimary;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search title or description...";
                txtSearch.ForeColor = Theme.TextSecondary;
            }

            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (departments.Count == 0)
            {
                MessageBox.Show(
                    "No departments were found in the database.",
                    "Subject Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string[] departmentNames = departments.Values.Concat(new[] { CommonCoursesDepartment }).ToArray();
            Dictionary<int, List<SubjectContext.ProgramChoice>> programsByDepartment =
                subjectContext.GetProgramsByDepartment();
            KeyValuePair<int, string> initialDepartment = departments.FirstOrDefault(pair =>
                programsByDepartment.ContainsKey(pair.Key) && programsByDepartment[pair.Key].Count > 0);

            if (initialDepartment.Value == null)
            {
                MessageBox.Show(
                    "No programs are configured in the database. Add programs first.",
                    "Subject Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            List<SubjectContext.ProgramChoice> allPrograms = programsByDepartment.Values
                .SelectMany(programList => programList)
                .OrderBy(program => program.ProgramTitle)
                .ToList();
            List<int> selectedProgramIDs = new List<int>();
            int selectedDepartmentID = initialDepartment.Key;
            string selectedProgramTitle = string.Empty;
            bool isMixSelection = false;
            bool isOpeningProgramPicker = false;
            const string programPrompt = "Click to select program(s)";

            using (var dlg = new SampleEntryDialog("Add New Subject", new[]
            {
                ("Title", "", (string[])null),
                ("Description", "", (string[])null),
                ("Lecture Units", "2", new[] { "0", "1", "2", "3", "4", "5" }),
                ("Laboratory Units", "1", new[] { "0", "1", "2", "3", "4", "5" }),
                ("Department", initialDepartment.Value, departmentNames),
                ("Category", "Program Subject", SubjectCategories),
                ("Program", programPrompt, (string[])null)
            }))
            {
                Action openProgramPicker = () =>
                {
                    if (isOpeningProgramPicker)
                        return;

                    if (isMixSelection && selectedDepartmentID <= 0)
                    {
                        MessageBox.Show(
                            dlg,
                            "The selected shared department is missing. Run the department split migration first.",
                            "Subject Management",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    List<SubjectContext.ProgramChoice> eligiblePrograms;
                    if (isMixSelection)
                    {
                        eligiblePrograms = allPrograms;
                    }
                    else if (!programsByDepartment.TryGetValue(selectedDepartmentID, out eligiblePrograms))
                    {
                        eligiblePrograms = new List<SubjectContext.ProgramChoice>();
                    }

                    if (eligiblePrograms.Count == 0)
                    {
                        MessageBox.Show(
                            dlg,
                            "No programs are configured for the selected department.",
                            "Subject Management",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    isOpeningProgramPicker = true;
                    try
                    {
                        using (var programPicker = new ProgramSelectionDialog(
                            eligiblePrograms, selectedProgramIDs))
                        {
                            if (programPicker.ShowDialog(dlg) != DialogResult.OK)
                                return;

                            selectedProgramIDs.Clear();
                            selectedProgramIDs.AddRange(
                                programPicker.SelectedPrograms.Select(program => program.ProgramID));

                            selectedProgramTitle = programPicker.SelectedPrograms[0].ProgramTitle;
                            string programSummary = programPicker.SelectedPrograms.Count <= 5
                                ? string.Join(", ", programPicker.SelectedPrograms
                                    .Select(program => program.ProgramTitle))
                                : programPicker.SelectedPrograms.Count + " programs selected";
                            dlg.SetInputText("Program", programSummary);
                        }
                    }
                    finally
                    {
                        isOpeningProgramPicker = false;
                    }
                };

                dlg.SetSelectionClickHandler("Program", (programSender, args) =>
                    openProgramPicker());

                dlg.SetSelectionChangedHandler("Department", (departmentSender, args) =>
                {
                    string selectedDepartment = dlg.GetInputValue("Department");
                    selectedProgramIDs.Clear();
                    selectedProgramTitle = string.Empty;
                    bool isCommonCourses = selectedDepartment == CommonCoursesDepartment;
                    isMixSelection = isCommonCourses || selectedDepartment == PathfitDepartment ||
                        selectedDepartment == NstpDepartment;
                    dlg.SetInputText("Program", programPrompt);
                    string defaultCategory = selectedDepartment == PathfitDepartment ? "PATHFit"
                        : selectedDepartment == NstpDepartment ? "NSTP"
                        : DefaultCategory(dlg.GetInputValue("Title"), isMixSelection);
                    dlg.SetInputText("Category", defaultCategory);

                    if (isCommonCourses)
                    {
                        selectedDepartmentID = mixDepartmentID;
                    }
                    else
                    {
                        KeyValuePair<int, string> department = departments
                            .FirstOrDefault(pair => pair.Value == selectedDepartment);

                        if (department.Value == null)
                            return;

                        selectedDepartmentID = department.Key;
                    }

                    if (isMixSelection)
                        openProgramPicker();
                });

                dlg.SetValidator(values =>
                {
                    if (string.IsNullOrWhiteSpace(values["Title"]))
                        return "Title is required.";

                    if (string.IsNullOrWhiteSpace(values["Description"]))
                        return "Description is required.";

                    if (string.IsNullOrWhiteSpace(values["Category"]))
                        return "Choose a subject category.";

                    if (selectedProgramIDs.Count == 0)
                        return "Select at least one program from the checklist.";

                    if (selectedDepartmentID <= 0)
                        return "The selected department is missing. Run the department split migration first.";

                    if (!int.TryParse(values["Lecture Units"], out int validatedLectureUnits) ||
                        !int.TryParse(values["Laboratory Units"], out int validatedLabUnits) ||
                        validatedLectureUnits < 0 || validatedLabUnits < 0 ||
                        validatedLectureUnits + validatedLabUnits < 1 || validatedLectureUnits + validatedLabUnits > 5)
                    {
                        return "Combined lecture and lab units must total between 1 and 5.";
                    }

                    return null;
                });
                dlg.SetPlaceholder("Title", "GE 1");
                dlg.SetPlaceholder("Description", "Understanding The Self");
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string title = dlg.Values["Title"].Trim();
                string description = dlg.Values["Description"].Trim();

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("Title is required.");
                    return;
                }

                if (!int.TryParse(dlg.Values["Lecture Units"], out int lectureUnits) ||
                    !int.TryParse(dlg.Values["Laboratory Units"], out int labUnits) ||
                    lectureUnits < 0 || labUnits < 0 || lectureUnits + labUnits < 1 || lectureUnits + labUnits > 5)
                {
                    MessageBox.Show("Combined lecture and lab units must total between 1 and 5.");
                    return;
                }
                Subject subject = new Subject
                {
                    Title = title,
                    Description = description,
                    LectureUnit = lectureUnits,
                    LabUnit = labUnits,
                    Program = selectedProgramTitle,
                    DepartmentID = selectedDepartmentID,
                    Category = dlg.Values["Category"],
                    IsMix = isMixSelection
                };

                if (subjectContext.AddSubject(subject, selectedProgramIDs))
                {
                    MessageBox.Show("Subject added successfully.");
                    LoadSubjects();
                }
                else
                {
                    MessageBox.Show("The subject could not be added. Check that its details and program selections are valid, then try again.",
                        "Add Subject Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private sealed class ProgramSelectionDialog : Form
        {
            private readonly CheckedListBox checkedPrograms = new CheckedListBox();
            private readonly TextBox txtSearchPrograms = new TextBox();
            private readonly List<SubjectContext.ProgramChoice> allPrograms;
            private List<SubjectContext.ProgramChoice> visiblePrograms;
            private readonly HashSet<int> selectedProgramIDs = new HashSet<int>();
            private bool updatingChecks;

            public List<SubjectContext.ProgramChoice> SelectedPrograms { get; private set; }

            public ProgramSelectionDialog(
                List<SubjectContext.ProgramChoice> programs,
                IEnumerable<int> previouslySelectedProgramIDs = null)
            {
                allPrograms = programs ?? new List<SubjectContext.ProgramChoice>();
                if (previouslySelectedProgramIDs != null)
                {
                    foreach (int programID in previouslySelectedProgramIDs)
                        selectedProgramIDs.Add(programID);
                }

                Text = "Select Programs";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(540, 560);
                SelectedPrograms = new List<SubjectContext.ProgramChoice>();

                Label instructions = new Label
                {
                    Text = "Choose the programs this subject applies to. All selects every program shown.",
                    AutoSize = false,
                    Location = new Point(16, 14),
                    Size = new Size(508, 42),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };

                Label searchLabel = new Label
                {
                    Text = "Search programs",
                    AutoSize = true,
                    Location = new Point(16, 60),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                txtSearchPrograms.Location = new Point(16, 82);
                txtSearchPrograms.Size = new Size(508, 28);
                txtSearchPrograms.Font = new Font("Segoe UI", 9F);
                txtSearchPrograms.TextChanged += txtSearchPrograms_TextChanged;

                checkedPrograms.CheckOnClick = true;
                checkedPrograms.IntegralHeight = false;
                checkedPrograms.Location = new Point(16, 120);
                checkedPrograms.Size = new Size(508, 362);
                checkedPrograms.Font = new Font("Segoe UI", 9F);
                checkedPrograms.ItemCheck += checkedPrograms_ItemCheck;
                UpdateProgramList();

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(330, 500),
                    Size = new Size(90, 34)
                };
                Button btnSelect = new Button
                {
                    Text = "Select",
                    Location = new Point(430, 500),
                    Size = new Size(94, 34)
                };
                btnSelect.Click += btnSelect_Click;

                Controls.Add(instructions);
                Controls.Add(searchLabel);
                Controls.Add(txtSearchPrograms);
                Controls.Add(checkedPrograms);
                Controls.Add(btnCancel);
                Controls.Add(btnSelect);
                CancelButton = btnCancel;
                AcceptButton = btnSelect;
            }

            private void txtSearchPrograms_TextChanged(object sender, EventArgs e)
            {
                UpdateProgramList();
            }

            private void UpdateProgramList()
            {
                string search = txtSearchPrograms.Text.Trim();
                visiblePrograms = allPrograms
                    .Where(program =>
                        string.IsNullOrEmpty(search) ||
                        program.ProgramTitle.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        program.ProgramName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        program.DepartmentName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                bool allVisibleSelected = visiblePrograms.Count > 0 &&
                    visiblePrograms.All(program => selectedProgramIDs.Contains(program.ProgramID));

                updatingChecks = true;
                checkedPrograms.BeginUpdate();
                checkedPrograms.Items.Clear();
                checkedPrograms.Items.Add("All", allVisibleSelected);
                foreach (SubjectContext.ProgramChoice program in visiblePrograms)
                    checkedPrograms.Items.Add(program, selectedProgramIDs.Contains(program.ProgramID));
                checkedPrograms.EndUpdate();
                updatingChecks = false;
            }

            private void checkedPrograms_ItemCheck(object sender, ItemCheckEventArgs e)
            {
                if (updatingChecks)
                    return;

                if (e.Index == 0)
                {
                    bool checkAll = e.NewValue == CheckState.Checked;
                    BeginInvoke(new MethodInvoker(() =>
                    {
                        updatingChecks = true;
                        foreach (SubjectContext.ProgramChoice program in visiblePrograms)
                        {
                            if (checkAll)
                                selectedProgramIDs.Add(program.ProgramID);
                            else
                                selectedProgramIDs.Remove(program.ProgramID);
                        }

                        for (int index = 1; index < checkedPrograms.Items.Count; index++)
                            checkedPrograms.SetItemChecked(index, checkAll);
                        updatingChecks = false;
                    }));
                    return;
                }

                SubjectContext.ProgramChoice changedProgram =
                    (SubjectContext.ProgramChoice)checkedPrograms.Items[e.Index];
                if (e.NewValue == CheckState.Checked)
                    selectedProgramIDs.Add(changedProgram.ProgramID);
                else
                    selectedProgramIDs.Remove(changedProgram.ProgramID);

                BeginInvoke(new MethodInvoker(() =>
                {
                    bool allChecked = visiblePrograms.Count > 0 &&
                        visiblePrograms.All(program => selectedProgramIDs.Contains(program.ProgramID));

                    updatingChecks = true;
                    checkedPrograms.SetItemChecked(0, allChecked);
                    updatingChecks = false;
                }));
            }

            private void btnSelect_Click(object sender, EventArgs e)
            {
                SelectedPrograms = allPrograms
                    .Where(program => selectedProgramIDs.Contains(program.ProgramID))
                    .ToList();

                if (SelectedPrograms.Count == 0)
                {
                    MessageBox.Show(
                        this,
                        "Select at least one program or choose All.",
                        "No Programs Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a subject to edit.");
                return;
            }

            int subjectID = Convert.ToInt32(
                dgvSubjects.SelectedRows[0].Cells["colSubjectID"].Value
            );

            Subject selectedSubject = subjectList.FirstOrDefault(
                subject => subject.SubjectID == subjectID
            );

            if (selectedSubject == null)
                return;

            string[] departmentNames = departments.Values.Concat(new[] { CommonCoursesDepartment }).ToArray();

            using (var dlg = new SampleEntryDialog("Edit Subject", new[]
            {
                ("Title", selectedSubject.Title, (string[])null),
                ("Description", selectedSubject.Description ?? string.Empty, (string[])null),
                ("Lecture Units", selectedSubject.LectureUnit.ToString(), new[] { "0", "1", "2", "3", "4", "5" }),
                ("Laboratory Units", selectedSubject.LabUnit.ToString(), new[] { "0", "1", "2", "3", "4", "5" }),
                ("Department", selectedSubject.DepartmentName, departmentNames),
                ("Category", selectedSubject.Category, SubjectCategories),
                ("Program", selectedSubject.Program, new[] { "BSIT", "BSCS", "BSIS", "All" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string title = dlg.Values["Title"].Trim();
                string description = dlg.Values["Description"].Trim();

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("Title is required.");
                    return;
                }

                if (!int.TryParse(dlg.Values["Lecture Units"], out int lectureUnits) ||
                    !int.TryParse(dlg.Values["Laboratory Units"], out int labUnits) ||
                    lectureUnits < 0 || labUnits < 0 || lectureUnits + labUnits < 1 || lectureUnits + labUnits > 5)
                {
                    MessageBox.Show("Combined lecture and lab units must total between 1 and 5.");
                    return;
                }
                bool isCommonCourses = dlg.Values["Department"] == CommonCoursesDepartment;
                bool isMix = isCommonCourses || dlg.Values["Department"] == PathfitDepartment ||
                    dlg.Values["Department"] == NstpDepartment;
                int departmentID = isCommonCourses
                    ? mixDepartmentID
                    : departments.First(pair => pair.Value == dlg.Values["Department"]).Key;
                if (isMix && departmentID <= 0)
                {
                    MessageBox.Show("The selected department is missing. Run the department split migration first.",
                        "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                selectedSubject.Title = title;
                selectedSubject.Description = description;
                selectedSubject.LectureUnit = lectureUnits;
                selectedSubject.LabUnit = labUnits;
                selectedSubject.Program = dlg.Values["Program"];
                selectedSubject.DepartmentID = departmentID;
                selectedSubject.IsMix = isMix;
                selectedSubject.Category = dlg.Values["Category"];

                if (subjectContext.UpdateSubject(selectedSubject))
                {
                    MessageBox.Show("Subject updated successfully.");
                    LoadSubjects();
                }
                else
                {
                    MessageBox.Show("The subject could not be updated. Check the subject details and try again.",
                        "Update Subject Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static string DefaultCategory(string title, bool isMix)
        {
            if (!isMix) return "Program Subject";
            string normalizedTitle = (title ?? string.Empty).Trim();
            if (normalizedTitle.StartsWith("GE ", StringComparison.OrdinalIgnoreCase)) return "General Education";
            if (normalizedTitle.StartsWith("PATHFit", StringComparison.OrdinalIgnoreCase)) return "PATHFit";
            if (normalizedTitle.StartsWith("NSTP", StringComparison.OrdinalIgnoreCase)) return "NSTP";
            return "Minor";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a subject to delete.");
                return;
            }

            int subjectID = Convert.ToInt32(
                dgvSubjects.SelectedRows[0].Cells["colSubjectID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this subject?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (subjectContext.DeleteSubject(subjectID))
                {
                    MessageBox.Show("Subject deleted successfully.");
                    LoadSubjects();
                }
                else
                {
                    MessageBox.Show(
                        "The subject could not be deleted. It may already have an academic offering or another related record.",
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
    }
}
