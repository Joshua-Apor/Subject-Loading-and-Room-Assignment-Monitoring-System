using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    internal sealed class SubjectOfferingMeetingDialog : Form
    {
        private readonly List<Subject> _subjects;
        private readonly List<Room> _rooms;
        private readonly ListBox _subjectList = new ListBox();
        private readonly TextBox _search = new TextBox();
        private readonly ComboBox _lectureType = new ComboBox();
        private readonly ComboBox _labType = new ComboBox();
        private readonly Label _timeSummary = new Label();
        private readonly Label _lectureSummary = new Label();
        private readonly Label _labSummary = new Label();
        private readonly Button _timeButton = new Button();
        private readonly Button _lectureDaysButton = new Button();
        private readonly Button _labDaysButton = new Button();
        private readonly RadioButton _manualDaysMode = new RadioButton();
        private readonly RadioButton _autoDaysMode = new RadioButton();
        private readonly Button _save = new Button();
        private List<string> _lectureDays = new List<string>();
        private List<string> _laboratoryDays = new List<string>();
        private TimeSpan? _sharedStartTime;
        private TimeSpan? _sharedEndTime;
        private int _lastSubjectID;
        private bool _refreshingSubjects;

        public SubjectOfferingContext.MeetingPattern LecturePattern { get; private set; }
        public SubjectOfferingContext.MeetingPattern LaboratoryPattern { get; private set; }
        public Subject SelectedSubject
        {
            get
            {
                SubjectOption selected = _subjectList.SelectedItem as SubjectOption;
                return selected == null ? null : selected.Subject;
            }
        }
        public string LectureRoomType { get { return _lectureType.SelectedItem as string; } }
        public string LaboratoryRoomType { get { return _labType.SelectedItem as string; } }
        public bool AutoSelectDays { get { return _autoDaysMode.Checked; } }

        public SubjectOfferingMeetingDialog(string semester, List<Subject> subjects, List<Room> rooms)
        {
            _subjects = subjects ?? new List<Subject>();
            _rooms = rooms ?? new List<Room>();
            Text = "Add Subject Offering";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(850, 650);
            BackColor = Color.FromArgb(244, 247, 245);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label { Text = "Add Offering  ·  " + semester, Location = new Point(0, 0), Size = new Size(850, 58), Padding = new Padding(22, 16, 12, 8), BackColor = Color.White, ForeColor = Theme.TextPrimary, Font = new Font("Segoe UI", 14F, FontStyle.Bold) });
            Controls.Add(MakeLabel("Select one subject", 22, 76, 370, 24));
            _search.Location = new Point(22, 103); _search.Size = new Size(390, 28);
            PlaceholderHelper.Apply(_search, "Search subjects...");
            _search.TextChanged += (s, e) => RefreshSubjects();
            Controls.Add(_search);
            _subjectList.Location = new Point(22, 137); _subjectList.Size = new Size(390, 390);
            _subjectList.SelectionMode = SelectionMode.One;
            _subjectList.BorderStyle = BorderStyle.FixedSingle;
            _subjectList.SelectedIndexChanged += (s, e) =>
            {
                if (!_refreshingSubjects) SubjectSelectionChanged();
            };
            Controls.Add(_subjectList);

            Controls.Add(MakeLabel("Room type and meeting time", 440, 76, 380, 24));
            Controls.Add(MakeLabel("Lecture room type", 440, 112, 360, 22));
            ConfigureCombo(_lectureType, 440, 137); Controls.Add(_lectureType);
            Controls.Add(MakeLabel("Laboratory room type", 440, 184, 360, 22));
            ConfigureCombo(_labType, 440, 209); Controls.Add(_labType);
            AddMeetingControls();
            Controls.Add(new Label { Text = "Lecture and laboratory use the same start and finish time. Auto mode finds vacant rooms for randomly selected days.", Location = new Point(440, 525), Size = new Size(368, 38), ForeColor = Theme.TextSecondary });
            Controls.Add(new Label { Text = "Room availability and generated subject codes use the semester shown above.", Location = new Point(22, 540), Size = new Size(786, 30), ForeColor = Theme.TextSecondary });

            Button cancel = new Button { Text = "Cancel", Location = new Point(598, 590), Size = new Size(100, 38), DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(229, 233, 231), FlatStyle = FlatStyle.Flat };
            cancel.FlatAppearance.BorderSize = 0; Controls.Add(cancel);
            _save.Text = "Add Offering"; _save.Location = new Point(708, 590); _save.Size = new Size(120, 38);
            _save.BackColor = Theme.Primary; _save.ForeColor = Color.White; _save.FlatStyle = FlatStyle.Flat;
            _save.FlatAppearance.BorderSize = 0; _save.Enabled = false;
            _save.Click += (s, e) => PrepareOffering();
            Controls.Add(_save); AcceptButton = _save; CancelButton = cancel;

            string[] types = _rooms.Select(r => r.room_type).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray();
            _lectureType.Items.AddRange(types);
            _labType.Items.AddRange(types.Where(x => !string.Equals(x, "Lecture Room", StringComparison.OrdinalIgnoreCase)).ToArray());
            if (_lectureType.Items.Count > 0) _lectureType.SelectedIndex = 0;
            if (_labType.Items.Count > 0) _labType.SelectedIndex = 0;
            RefreshSubjects();
            UpdateControls();
        }

        private void AddMeetingControls()
        {
            ConfigureActionButton(_timeButton, "Set shared start and finish time", 440, 260, ChooseSharedTime);
            _timeSummary.Location = new Point(440, 298); _timeSummary.Size = new Size(368, 28);
            _timeSummary.ForeColor = Theme.TextSecondary; _timeSummary.Text = "No meeting time selected";
            Controls.Add(_timeSummary);

            ConfigureActionButton(_lectureDaysButton, "Choose lecture days", 440, 332,
                (s, e) => ChooseDays("Lecture"));
            _lectureSummary.Location = new Point(440, 370); _lectureSummary.Size = new Size(368, 28);
            _lectureSummary.ForeColor = Theme.TextSecondary; _lectureSummary.Text = "Select a subject to see required lecture days";
            Controls.Add(_lectureSummary);

            ConfigureActionButton(_labDaysButton, "Choose laboratory days", 440, 404,
                (s, e) => ChooseDays("Laboratory"));
            _labSummary.Location = new Point(440, 442); _labSummary.Size = new Size(368, 28);
            _labSummary.ForeColor = Theme.TextSecondary; _labSummary.Text = "Select a subject to see required laboratory days";
            Controls.Add(_labSummary);

            _manualDaysMode.Text = "Select days manually";
            _manualDaysMode.Location = new Point(440, 478);
            _manualDaysMode.Size = new Size(165, 26);
            _manualDaysMode.Checked = true;
            _manualDaysMode.ForeColor = Theme.TextPrimary;
            _autoDaysMode.Text = "Auto-pick vacant days";
            _autoDaysMode.Location = new Point(610, 478);
            _autoDaysMode.Size = new Size(198, 26);
            _autoDaysMode.ForeColor = Theme.TextPrimary;
            _manualDaysMode.CheckedChanged += (s, e) => UpdateControls();
            _autoDaysMode.CheckedChanged += (s, e) => UpdateControls();
            Controls.Add(_manualDaysMode);
            Controls.Add(_autoDaysMode);
        }

        private void ConfigureActionButton(Button button, string text, int x, int y, EventHandler click)
        {
            button.Text = text; button.Location = new Point(x, y); button.Size = new Size(368, 36);
            button.BackColor = Theme.Primary; button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand; button.Click += click;
            Controls.Add(button);
        }

        private void ChooseSharedTime(object sender, EventArgs e)
        {
            using (MeetingTimePickerDialog dialog = new MeetingTimePickerDialog(_sharedStartTime, _sharedEndTime))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                _sharedStartTime = dialog.StartTime;
                _sharedEndTime = dialog.EndTime;
                _timeSummary.Text = DateTime.Today.Add(_sharedStartTime.Value).ToString("h:mm tt") +
                    " - " + DateTime.Today.Add(_sharedEndTime.Value).ToString("h:mm tt");
                _timeSummary.ForeColor = Theme.PrimaryDark;
            }
            UpdateControls();
        }

        private void ChooseDays(string component)
        {
            Subject subject = SelectedSubject;
            if (subject == null) return;
            bool lecture = component == "Lecture";
            int requiredDays = lecture ? subject.LectureUnit : subject.LabUnit;
            List<string> selectedDays = lecture ? _lectureDays : _laboratoryDays;
            List<string> unavailableDays = lecture ? _laboratoryDays : _lectureDays;
            using (MeetingDaysPickerDialog dialog = new MeetingDaysPickerDialog(component,
                requiredDays, selectedDays, unavailableDays))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (lecture) _lectureDays = dialog.SelectedDays;
                else _laboratoryDays = dialog.SelectedDays;
            }
            UpdateControls();
        }

        private void RefreshSubjects()
        {
            string query = (_search.Text ?? "").Trim();
            SubjectOption previous = _subjectList.SelectedItem as SubjectOption;
            int previousID = previous == null ? 0 : previous.Subject.SubjectID;
            _refreshingSubjects = true;
            _subjectList.BeginUpdate(); _subjectList.Items.Clear();
            foreach (Subject subject in _subjects.Where(s => string.IsNullOrEmpty(query) ||
                (s.Title ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (s.Program ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (s.DepartmentName ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                int index = _subjectList.Items.Add(new SubjectOption(subject));
                if (subject.SubjectID == previousID) _subjectList.SelectedIndex = index;
            }
            _subjectList.EndUpdate();
            _refreshingSubjects = false;
            SubjectSelectionChanged();
        }

        private void SubjectSelectionChanged()
        {
            Subject selected = SelectedSubject;
            int selectedID = selected == null ? 0 : selected.SubjectID;
            if (selectedID != _lastSubjectID)
            {
                _lectureDays.Clear();
                _laboratoryDays.Clear();
                _lastSubjectID = selectedID;
            }
            UpdateControls();
        }

        private void UpdateControls()
        {
            Subject selected = SelectedSubject;
            bool lecture = selected != null && selected.LectureUnit > 0;
            bool lab = selected != null && selected.LabUnit > 0;
            bool hasComponents = lecture || lab;
            _lectureType.Enabled = lecture; _labType.Enabled = lab;
            _timeButton.Enabled = hasComponents;
            bool validDayCount = selected != null && hasComponents && selected.LectureUnit + selected.LabUnit <= 6;
            _manualDaysMode.Enabled = validDayCount;
            _autoDaysMode.Enabled = validDayCount;
            _lectureDaysButton.Enabled = lecture && selected.LectureUnit <= 6 && _manualDaysMode.Checked;
            _labDaysButton.Enabled = lab && selected.LabUnit <= 6 && _manualDaysMode.Checked;

            _lectureDaysButton.Text = lecture
                ? "Choose lecture days (" + selected.LectureUnit + " required)"
                : "Lecture days not required";
            _labDaysButton.Text = lab
                ? "Choose laboratory days (" + selected.LabUnit + " required)"
                : "Laboratory days not required";

            _lectureSummary.Text = GetDaySummary("Lecture", lecture ? selected.LectureUnit : 0, _lectureDays);
            _labSummary.Text = GetDaySummary("Laboratory", lab ? selected.LabUnit : 0, _laboratoryDays);
            if (_autoDaysMode.Checked && lecture && selected.LectureUnit <= 6)
                _lectureSummary.Text = "Auto: find " + selected.LectureUnit + " vacant weekday(s)";
            if (_autoDaysMode.Checked && lab && selected.LabUnit <= 6)
                _labSummary.Text = "Auto: find " + selected.LabUnit + " different vacant weekday(s)";
            if (lecture && lab && selected.LectureUnit + selected.LabUnit > 6)
            {
                _lectureSummary.Text = "Lecture and laboratory need more than six distinct weekdays";
                _labSummary.Text = "Reduce the required unit count or change the subject units";
            }
            _lectureSummary.ForeColor = _lectureDays.Count == (lecture ? selected.LectureUnit : 0) && lecture
                ? Theme.PrimaryDark : Theme.TextSecondary;
            _labSummary.ForeColor = _laboratoryDays.Count == (lab ? selected.LabUnit : 0) && lab
                ? Theme.PrimaryDark : Theme.TextSecondary;

            _save.Enabled = selected != null && hasComponents &&
                (!lecture || (_lectureType.SelectedItem != null && HasSharedTime() && selected.LectureUnit <= 6 &&
                    (_autoDaysMode.Checked || _lectureDays.Count == selected.LectureUnit))) &&
                (!lab || (_labType.SelectedItem != null && HasSharedTime() && selected.LabUnit <= 6 &&
                    (_autoDaysMode.Checked || _laboratoryDays.Count == selected.LabUnit))) &&
                !(lecture && lab && selected.LectureUnit + selected.LabUnit > 6);
        }

        private string GetDaySummary(string component, int requiredCount, List<string> selectedDays)
        {
            if (requiredCount <= 0) return component + " is not required for this subject";
            if (requiredCount > 6) return "This subject requires more days than the Monday-Saturday schedule allows";
            if (selectedDays.Count == 0) return "Choose exactly " + requiredCount + " day(s)";
            return string.Join(", ", selectedDays) + "  (" + selectedDays.Count + " of " + requiredCount + " days)";
        }

        private bool HasSharedTime()
        {
            return _sharedStartTime.HasValue && _sharedEndTime.HasValue;
        }

        private void PrepareOffering()
        {
            Subject subject = SelectedSubject;
            if (subject == null) return;
            if (subject.LectureUnit > 0)
                LecturePattern = new SubjectOfferingContext.MeetingPattern
                {
                    Days = AutoSelectDays ? new List<string>() : new List<string>(_lectureDays),
                    StartTime = _sharedStartTime.Value,
                    EndTime = _sharedEndTime.Value
                };
            if (subject.LabUnit > 0)
                LaboratoryPattern = new SubjectOfferingContext.MeetingPattern
                {
                    Days = AutoSelectDays ? new List<string>() : new List<string>(_laboratoryDays),
                    StartTime = _sharedStartTime.Value,
                    EndTime = _sharedEndTime.Value
                };
            DialogResult = DialogResult.OK;
            Close();
        }
        private static Label MakeLabel(string text, int x, int y, int width, int height)
        {
            return new Label { Text = text, Location = new Point(x, y), Size = new Size(width, height), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Theme.TextPrimary };
        }
        private static void ConfigureCombo(ComboBox combo, int x, int y)
        {
            combo.Location = new Point(x, y); combo.Size = new Size(368, 30); combo.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private sealed class SubjectOption
        {
            public Subject Subject { get; private set; }
            public SubjectOption(Subject subject) { Subject = subject; }
            public override string ToString() { return Subject.Title + "  ·  " + Subject.DepartmentName + "  ·  " + Subject.LectureUnit + " Lec / " + Subject.LabUnit + " Lab"; }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // SubjectOfferingMeetingDialog
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "SubjectOfferingMeetingDialog";
            this.ResumeLayout(false);

        }
    }

    internal sealed class MeetingDaysPickerDialog : Form
    {
        private readonly int _requiredDays;
        private readonly CheckedListBox _days = new CheckedListBox();
        private readonly Button _save = new Button();
        public List<string> SelectedDays { get; private set; }

        public MeetingDaysPickerDialog(string component, int requiredDays, List<string> currentDays,
            List<string> unavailableDays)
        {
            _requiredDays = requiredDays;
            Text = "Choose " + component + " Days";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(360, 330);
            BackColor = Color.White;

            Controls.Add(new Label
            {
                Text = "Select exactly " + requiredDays + " weekday(s); other component days are unavailable",
                Location = new Point(20, 18), Size = new Size(320, 38),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });
            _days.Location = new Point(20, 64);
            _days.Size = new Size(320, 205);
            _days.CheckOnClick = true;
            foreach (string day in new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" })
                if (unavailableDays == null || !unavailableDays.Contains(day, StringComparer.OrdinalIgnoreCase))
                    _days.Items.Add(day, currentDays != null && currentDays.Contains(day));
            _days.ItemCheck += DayItemCheck;
            Controls.Add(_days);

            Button cancel = new Button
            {
                Text = "Cancel", Location = new Point(145, 285), Size = new Size(90, 36),
                DialogResult = DialogResult.Cancel
            };
            _save.Text = "Use Days";
            _save.Location = new Point(245, 285);
            _save.Size = new Size(95, 36);
            _save.BackColor = Theme.Primary;
            _save.ForeColor = Color.White;
            _save.FlatStyle = FlatStyle.Flat;
            _save.FlatAppearance.BorderSize = 0;
            _save.Enabled = _days.CheckedItems.Count == _requiredDays;
            _save.Click += (s, e) => SaveDays();
            Controls.Add(cancel);
            Controls.Add(_save);
            AcceptButton = _save;
            CancelButton = cancel;
        }

        private void DayItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked && e.CurrentValue != CheckState.Checked &&
                _days.CheckedItems.Count >= _requiredDays)
            {
                e.NewValue = CheckState.Unchecked;
                return;
            }
            BeginInvoke((MethodInvoker)(() => _save.Enabled = _days.CheckedItems.Count == _requiredDays));
        }

        private void SaveDays()
        {
            if (_days.CheckedItems.Count != _requiredDays) return;
            SelectedDays = _days.CheckedItems.Cast<string>().ToList();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal sealed class MeetingTimePickerDialog : Form
    {
        private readonly ComboBox _start = new ComboBox();
        private readonly ComboBox _end = new ComboBox();
        public TimeSpan StartTime { get; private set; }
        public TimeSpan EndTime { get; private set; }

        public MeetingTimePickerDialog(TimeSpan? currentStart, TimeSpan? currentEnd)
        {
            Text = "Choose Shared Meeting Time"; StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(430, 245); BackColor = Color.White;
            Controls.Add(new Label { Text = "Start time", Location = new Point(20, 22), Size = new Size(180, 22) });
            Controls.Add(new Label { Text = "Finish time", Location = new Point(220, 22), Size = new Size(180, 22) });
            ConfigureTimeCombo(_start, 20, 48);
            ConfigureTimeCombo(_end, 220, 48);
            Controls.Add(_start);
            Controls.Add(_end);
            _start.SelectedIndexChanged += (s, e) => RefreshEndTimes(currentEnd);
            PopulateStartTimes(currentStart);
            RefreshEndTimes(currentEnd);
            Controls.Add(new Label { Text = "Morning classes end by 12:00 PM. Afternoon classes begin at 12:30 PM and end by 9:30 PM.", Location = new Point(20, 90), Size = new Size(390, 38), ForeColor = Theme.TextSecondary });
            Button cancel = new Button { Text = "Cancel", Location = new Point(220, 175), Size = new Size(90, 38), DialogResult = DialogResult.Cancel };
            Button save = new Button { Text = "Use Meeting Time", Location = new Point(315, 175), Size = new Size(105, 38), BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.FlatAppearance.BorderSize = 0; save.Click += (s, e) => SaveTime();
            Controls.Add(cancel); Controls.Add(save); AcceptButton = save; CancelButton = cancel;
        }

        private static void ConfigureTimeCombo(ComboBox combo, int x, int y)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Location = new Point(x, y);
            combo.Size = new Size(180, 30);
        }

        private void PopulateStartTimes(TimeSpan? preferred)
        {
            _start.BeginUpdate();
            _start.Items.Clear();
            for (int minutes = 7 * 60; minutes <= 11 * 60 + 30; minutes += 30)
                AddTimeOption(_start, TimeSpan.FromMinutes(minutes));
            for (int minutes = 12 * 60 + 30; minutes < 21 * 60 + 30; minutes += 30)
                AddTimeOption(_start, TimeSpan.FromMinutes(minutes));
            _start.EndUpdate();
            SelectTime(_start, preferred ?? TimeSpan.FromHours(7));
        }

        private void RefreshEndTimes(TimeSpan? preferred)
        {
            TimeOption selectedStart = _start.SelectedItem as TimeOption;
            if (selectedStart == null) return;

            _end.BeginUpdate();
            _end.Items.Clear();
            int firstEndMinute = (int)selectedStart.Value.TotalMinutes + 30;
            int lastEndMinute = selectedStart.Value < TimeSpan.FromHours(12)
                ? 12 * 60
                : 21 * 60 + 30;
            for (int minutes = firstEndMinute; minutes <= lastEndMinute; minutes += 30)
                AddTimeOption(_end, TimeSpan.FromMinutes(minutes));
            _end.EndUpdate();

            TimeSpan defaultEnd = selectedStart.Value.Add(TimeSpan.FromHours(1));
            if (defaultEnd > TimeSpan.FromMinutes(lastEndMinute)) defaultEnd = TimeSpan.FromMinutes(lastEndMinute);
            SelectTime(_end, preferred ?? defaultEnd);
        }

        private static void AddTimeOption(ComboBox combo, TimeSpan value)
        {
            combo.Items.Add(new TimeOption(value));
        }

        private static void SelectTime(ComboBox combo, TimeSpan value)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (((TimeOption)combo.Items[i]).Value == value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private sealed class TimeOption
        {
            public TimeSpan Value { get; private set; }
            public TimeOption(TimeSpan value) { Value = value; }
            public override string ToString() { return DateTime.Today.Add(Value).ToString("h:mm tt"); }
        }

        private void SaveTime()
        {
            TimeOption startOption = _start.SelectedItem as TimeOption;
            TimeOption endOption = _end.SelectedItem as TimeOption;
            if (startOption == null || endOption == null)
            {
                MessageBox.Show("Choose a valid start and finish time.", "Invalid Meeting Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartTime = startOption.Value;
            EndTime = endOption.Value;
            DialogResult = DialogResult.OK; Close();
        }
    }
}
