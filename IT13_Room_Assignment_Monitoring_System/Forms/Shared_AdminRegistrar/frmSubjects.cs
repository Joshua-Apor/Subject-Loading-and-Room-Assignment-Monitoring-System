
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSubjects : UserControl
    {
        private readonly SubjectContext subjectContext = new SubjectContext();
        private Dictionary<int, string> departments = new Dictionary<int, string>();
        private List<Subject> subjectList = new List<Subject>();

        public frmSubjects()
        {
            InitializeComponent();

            LoadDepartments();
            LoadSubjects();

            cmbDept.SelectedIndexChanged += cmbDept_SelectedIndexChanged;
        }

        private void LoadDepartments()
        {
            departments = subjectContext.GetDepartments();

            cmbDept.Items.Clear();
            cmbDept.Items.Add("All Departments");

            foreach (string department in departments.Values)
            {
                cmbDept.Items.Add(department);
            }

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
                     subject.DepartmentName == selectedDepartment))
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

            string[] departmentNames = departments.Values.ToArray();

            using (var dlg = new SampleEntryDialog("Add New Subject", new[]
            {
                ("Title", "", (string[])null),
                ("Description", "", (string[])null),
                ("Lecture Units", "2", new[] { "0", "1", "2", "3", "4", "5" }),
                ("Laboratory Units", "1", new[] { "0", "1", "2", "3", "4", "5" }),
                ("Department", departmentNames[0], departmentNames),
                ("Program", "BSIT", new[] { "BSIT", "BSCS", "BSIS", "All" })
            }))
            {
                dlg.SetValidator(values =>
                {
                    if (string.IsNullOrWhiteSpace(values["Title"]))
                        return "Title is required.";

                    if (string.IsNullOrWhiteSpace(values["Description"]))
                        return "Description is required.";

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
                int departmentID = departments
                    .First(pair => pair.Value == dlg.Values["Department"])
                    .Key;

                Subject subject = new Subject
                {
                    Title = title,
                    Description = description,
                    LectureUnit = lectureUnits,
                    LabUnit = labUnits,
                    Program = dlg.Values["Program"],
                    DepartmentID = departmentID
                };

                if (subjectContext.AddSubject(subject))
                {
                    MessageBox.Show("Subject added successfully.");
                    LoadSubjects();
                }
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

            string[] departmentNames = departments.Values.ToArray();

            using (var dlg = new SampleEntryDialog("Edit Subject", new[]
            {
                ("Title", selectedSubject.Title, (string[])null),
                ("Description", selectedSubject.Description ?? string.Empty, (string[])null),
                ("Lecture Units", selectedSubject.LectureUnit.ToString(), new[] { "0", "1", "2", "3", "4", "5" }),
                ("Laboratory Units", selectedSubject.LabUnit.ToString(), new[] { "0", "1", "2", "3", "4", "5" }),
                ("Department", selectedSubject.DepartmentName, departmentNames),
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
                int departmentID = departments
                    .First(pair => pair.Value == dlg.Values["Department"])
                    .Key;

                selectedSubject.Title = title;
                selectedSubject.Description = description;
                selectedSubject.LectureUnit = lectureUnits;
                selectedSubject.LabUnit = labUnits;
                selectedSubject.Program = dlg.Values["Program"];
                selectedSubject.DepartmentID = departmentID;

                if (subjectContext.UpdateSubject(selectedSubject))
                {
                    MessageBox.Show("Subject updated successfully.");
                    LoadSubjects();
                }
            }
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
