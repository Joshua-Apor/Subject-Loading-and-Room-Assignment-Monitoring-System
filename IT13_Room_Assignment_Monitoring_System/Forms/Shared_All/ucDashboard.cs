using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Forms.Shared_All;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucDashboard : UserControl
    {
        private const int RefreshIntervalMs = 15000;
        private const int MaxNoticesShown = 15;

        private readonly DashboardContext _context = new DashboardContext();
        private readonly Timer _refreshTimer = new Timer();
        private readonly NavTarget[] _cardTargets = new NavTarget[5];
        private static readonly Font StatusFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        private bool _facultyView;
        private bool _offlineWarningShown;
        private string _liveSignature;
        private string _noticeSignature;

        /// <summary>Raised when the user clicks a card, notice or class row. frmMain performs the actual navigation.</summary>
        public event Action<NavTarget> NavigationRequested;

        public ucDashboard()
        {
            InitializeComponent();

            tlpStats.Resize += (s, e) => LayoutStatCards();
            SizeChanged += (s, e) => LayoutStatCards();
            LayoutStatCards();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            ConfigureForRole();
            FitStatTitles();
            WireNavigation();

            flowNotices.SizeChanged += (s, e) => ResizeNotices();
            dgvLiveSchedule.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) Navigate(NavTarget.Schedules);
            };

            LoadDashboard(false);

            _refreshTimer.Interval = RefreshIntervalMs;
            _refreshTimer.Tick += (s, e) =>
            {
                if (IsHandleCreated && Visible) LoadDashboard(false);
            };
            _refreshTimer.Start();

            Disposed += (s, e) =>
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            };
        }

        // ---------------------------------------------------------------
        //  Stat card layout
        // ---------------------------------------------------------------

        private const int StatCardGap = 12;

        /// <summary>Lays the five stat cards out side by side with equal widths, always filling the row.</summary>
        private void LayoutStatCards()
        {
            Panel[] cards = { cardStat1, cardStat2, cardStat3, cardStat4, cardStat5 };

            int width = tlpStats.ClientSize.Width;
            int height = tlpStats.ClientSize.Height;
            if (width <= 0 || height <= 0) return;

            int gap = StatCardGap;
            int cardWidth = Math.Max(1, (width - gap * (cards.Length - 1)) / cards.Length);

            tlpStats.SuspendLayout();
            for (int i = 0; i < cards.Length; i++)
            {
                // The last card takes whatever is left so the row ends flush with the panel below it.
                int left = i * (cardWidth + gap);
                int w = i == cards.Length - 1 ? Math.Max(1, width - left) : cardWidth;
                cards[i].SetBounds(left, 0, w, height);
            }
            tlpStats.ResumeLayout();

            FitStatTitles();
        }

        /// <summary>Shrinks a stat title just enough to fit its card instead of cutting it off with "...".</summary>
        private void FitStatTitles()
        {
            Label[] titles = { lblStat1Title, lblStat2Title, lblStat3Title, lblStat4Title, lblStat5Title };
            Label[] subs = { lblStat1Sub, lblStat2Sub, lblStat3Sub, lblStat4Sub, lblStat5Sub };

            foreach (Label title in titles) FitLabel(title, 8.5F, 7F, FontStyle.Bold);
            foreach (Label sub in subs) FitLabel(sub, 8.5F, 7.5F, FontStyle.Regular);
        }

        private static void FitLabel(Label label, float maxSize, float minSize, FontStyle style)
        {
            if (label.Width <= 0 || string.IsNullOrEmpty(label.Text)) return;

            float size = maxSize;
            while (size > minSize)
            {
                using (Font probe = new Font("Segoe UI", size, style))
                {
                    int textWidth = TextRenderer.MeasureText(label.Text, probe, new Size(int.MaxValue, label.Height),
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                    if (textWidth <= label.Width) break;
                }
                size -= 0.5F;
            }

            if (Math.Abs(label.Font.Size - size) > 0.01F)
                label.Font = new Font("Segoe UI", size, style);
        }

        // ---------------------------------------------------------------
        //  Role-based setup
        // ---------------------------------------------------------------

        private void ConfigureForRole()
        {
            _facultyView = SessionManager.IsFaculty();

            if (_facultyView)
            {
                lblStat1Title.Text = "MY ASSIGNED SUBJECTS";
                lblStat2Title.Text = "MY TEACHING LOAD (UNITS)";
                lblStat3Title.Text = "VIEW SCHEDULE";
                lblStat4Title.Text = "MY SCHEDULED CLASSES";
                lblStat5Title.Text = "MY NOTIFICATIONS";

                _cardTargets[0] = NavTarget.Schedules;
                _cardTargets[1] = NavTarget.Schedules;
                _cardTargets[2] = NavTarget.Schedules; // overridden: opens the teaching schedule calendar
                _cardTargets[3] = NavTarget.Schedules;
                _cardTargets[4] = NavTarget.Schedules;

                lblAlertsTitle.Text = "My Notifications";
            }
            else
            {
                lblStat1Title.Text = "TOTAL REGISTERED SUBJECTS";
                lblStat2Title.Text = "TOTAL FACULTY MEMBERS";
                lblStat3Title.Text = "AVAILABLE ROOMS";
                lblStat4Title.Text = "SCHEDULED CLASSES";
                lblStat5Title.Text = "PENDING NOTIFICATIONS";

                _cardTargets[0] = NavTarget.Subjects;
                _cardTargets[1] = NavTarget.FacultyLoading;
                _cardTargets[2] = NavTarget.Rooms;
                _cardTargets[3] = NavTarget.Schedules;
                _cardTargets[4] = NavTarget.FacultyLoading;

                lblAlertsTitle.Text = "Pending Notifications";
            }
        }

        private void WireNavigation()
        {
            Control[][] cards =
            {
                new Control[] { cardStat1, barStat1, lblStat1Title, lblStat1Val, lblStat1Sub },
                new Control[] { cardStat2, barStat2, lblStat2Title, lblStat2Val, lblStat2Sub },
                new Control[] { cardStat3, barStat3, lblStat3Title, lblStat3Val, lblStat3Sub },
                new Control[] { cardStat4, barStat4, lblStat4Title, lblStat4Val, lblStat4Sub },
                new Control[] { cardStat5, barStat5, lblStat5Title, lblStat5Val, lblStat5Sub }
            };

            for (int i = 0; i < cards.Length; i++)
            {
                NavTarget target = _cardTargets[i];
                bool allowed = SessionManager.CanAccess(target);

                foreach (Control part in cards[i])
                {
                    if (!allowed) continue;

                    part.Cursor = Cursors.Hand;
                    if (_facultyView && i == 2)
                        part.Click += (s, e) => OpenMyScheduleCalendar();
                    else
                        part.Click += (s, e) => Navigate(target);
                }
            }
        }

        private void OpenMyScheduleCalendar()
        {
            ScheduleCalendarDialog.ShowForCurrentFaculty(FindForm());
        }

        private void Navigate(NavTarget target)
        {
            if (!SessionManager.CanAccess(target))
                target = NavTarget.Schedules;

            // Defer so the view is not disposed while it is still inside its own click handler.
            BeginInvoke(new Action(() => NavigationRequested?.Invoke(target)));
        }

        // ---------------------------------------------------------------
        //  Loading
        // ---------------------------------------------------------------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboard(true);
        }

        private void LoadDashboard(bool manual)
        {
            if (!SessionManager.IsLoggedIn) return;

            DashboardContext.DashboardSnapshot snap;

            try
            {
                snap = _context.Load(_facultyView, SessionManager.CurrentUser.userID);
            }
            catch (Exception ex)
            {
                snap = new DashboardContext.DashboardSnapshot { Error = ex.Message };
            }

            if (snap.Error != null)
            {
                ShowOffline(snap.Error, manual);
                return;
            }

            _offlineWarningShown = false;
            if (!_refreshTimer.Enabled) _refreshTimer.Start();

            lblLiveBadge.Text = "\u25cf LIVE MONITORING";
            lblLiveBadge.BackColor = Theme.AccentSoft;
            lblLiveBadge.ForeColor = Theme.Primary;

            BindStats(snap);
            BindLiveSchedule(snap);
            BindNotifications(snap);

            lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm:ss tt",
                System.Globalization.CultureInfo.InvariantCulture) + "  \u2022  " + snap.SemesterLabel;
        }

        private void ShowOffline(string error, bool manual)
        {
            // Stop polling so a dead database does not freeze the UI every 15 seconds.
            _refreshTimer.Stop();

            lblLiveBadge.Text = "\u25cf OFFLINE";
            lblLiveBadge.BackColor = Theme.WarningBg;
            lblLiveBadge.ForeColor = Theme.WarningText;
            lblUpdated.Text = "Database unavailable \u2013 auto-refresh paused. Click Refresh to retry.";

            if (manual || !_offlineWarningShown)
            {
                _offlineWarningShown = true;

                MessageBox.Show(
                    "The dashboard could not load data from the database:\n" + error,
                    "Database Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ---------------------------------------------------------------
        //  Binding
        // ---------------------------------------------------------------

        private void BindStats(DashboardContext.DashboardSnapshot snap)
        {
            lblStat1Val.Text = snap.TotalSubjects.ToString();
            if (_facultyView)
            {
                lblStat3Val.Text = "Open";
                lblStat3Sub.Text = "opens your teaching schedule calendar";
            }
            else
            {
                lblStat3Val.Text = snap.AvailableRooms.ToString();
                lblStat3Sub.Text = "of " + snap.TotalRooms + " total rooms";
            }
            lblStat4Val.Text = snap.ScheduledClasses.ToString();
            lblStat4Sub.Text = snap.TodayClasses.Count + " today \u2022 " + snap.ClassesInSession + " ongoing";

            if (_facultyView)
            {
                lblStat1Sub.Text = "assigned this semester";
                lblStat2Val.Text = snap.MyAssignedUnits + " / " + snap.MyMaxUnits;

                if (snap.MyMaxUnits <= 0)
                    lblStat2Sub.Text = "No faculty profile found";
                else if (snap.MyAssignedUnits > snap.MyMaxUnits)
                    lblStat2Sub.Text = "Overloaded by " + (snap.MyAssignedUnits - snap.MyMaxUnits) + " units";
                else
                    lblStat2Sub.Text = (snap.MyMaxUnits - snap.MyAssignedUnits) + " units remaining";
            }
            else
            {
                lblStat1Sub.Text = snap.SubjectsOffered + " offered this semester";
                lblStat2Val.Text = snap.TotalFaculty.ToString();
                lblStat2Sub.Text = snap.FacultyWithLoad + " with teaching load";
            }

            int count = snap.NotificationCount;
            lblStat5Val.Text = count.ToString();
            lblStat5Sub.Text = count == 0 ? "All clear" : "Needs attention";
            lblStat5Sub.ForeColor = count == 0 ? Theme.Primary : Theme.WarningText;
            lblStat5Val.ForeColor = count == 0 ? Theme.TextPrimary : Theme.WarningText;
            barStat5.BackColor = count == 0 ? Theme.Accent : Theme.WarningText;

            FitStatTitles();
        }

        private void BindLiveSchedule(DashboardContext.DashboardSnapshot snap)
        {
            lblLiveTitle.Text = (_facultyView ? "My Classes" : "Live Class Schedule") +
                                " (Today - " + DateTime.Now.DayOfWeek + ")";

            string signature = snap.SemID + "#" + string.Join("|", snap.TodayClasses.Select(c =>
                c.Time + ";" + c.Subject + ";" + c.SubjectCode + ";" + c.Faculty + ";" + c.Room + ";" + c.Status));

            // Skip the rebuild when nothing changed so the grid keeps its scroll position and selection.
            if (signature == _liveSignature) return;
            _liveSignature = signature;

            dgvLiveSchedule.Rows.Clear();

            if (snap.TodayClasses.Count == 0)
            {
                dgvLiveSchedule.Rows.Add(
                    "\u2014",
                    snap.SemID > 0 ? "No classes scheduled today" : "No available academic semester",
                    "", "", "", "");
                return;
            }

            foreach (DashboardContext.LiveClassRow row in snap.TodayClasses)
            {
                int index = dgvLiveSchedule.Rows.Add(
                    row.Time, row.Subject, row.SubjectCode, row.Faculty, row.Room, row.Status);

                DataGridViewCell statusCell = dgvLiveSchedule.Rows[index].Cells[colStatus.Index];
                statusCell.Style.Font = StatusFont;

                switch (row.Status)
                {
                    case "Ongoing":
                        statusCell.Style.ForeColor = Theme.Primary;
                        break;
                    case "Up Next":
                        statusCell.Style.ForeColor = Theme.WarningText;
                        break;
                    case "Completed":
                        statusCell.Style.ForeColor = Theme.TextSecondary;
                        break;
                    default:
                        statusCell.Style.ForeColor = Theme.TextPrimary;
                        break;
                }
            }

            dgvLiveSchedule.ClearSelection();
        }

        private void BindNotifications(DashboardContext.DashboardSnapshot snap)
        {
            int count = snap.NotificationCount;

            lblAlertsCount.Text = count.ToString();
            lblAlertsCount.BackColor = count == 0 ? Theme.AccentSoft : Theme.WarningBg;
            lblAlertsCount.ForeColor = count == 0 ? Theme.Primary : Theme.WarningText;

            string signature = string.Join("|", snap.Notifications.Select(n => n.Title + ";" + n.Description));
            if (signature == _noticeSignature) return;
            _noticeSignature = signature;

            flowNotices.SuspendLayout();

            List<Control> old = flowNotices.Controls.Cast<Control>().ToList();
            flowNotices.Controls.Clear();
            foreach (Control c in old) c.Dispose();

            if (count == 0)
            {
                flowNotices.Controls.Add(BuildNotice(
                    "All clear",
                    _facultyView ? "You have no pending notifications." : "No pending approvals, overloads or unassigned subjects.",
                    false, null));
            }
            else
            {
                foreach (DashboardContext.NotificationItem item in snap.Notifications.Take(MaxNoticesShown))
                {
                    NavTarget target = item.Target;
                    flowNotices.Controls.Add(BuildNotice(item.Title, item.Description, item.IsWarning, target));
                }

                if (count > MaxNoticesShown)
                {
                    flowNotices.Controls.Add(BuildNotice(
                        "+ " + (count - MaxNoticesShown) + " more",
                        "Open the module to review the remaining items.",
                        false, snap.Notifications[MaxNoticesShown].Target));
                }
            }

            flowNotices.ResumeLayout();
            ResizeNotices();
        }

        private Panel BuildNotice(string title, string description, bool warning, NavTarget? target)
        {
            Panel panel = new Panel
            {
                BackColor = warning ? Theme.WarningBg : Theme.AccentSoft,
                Height = 66,
                Width = NoticeWidth(),
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(10, 8, 10, 8)
            };

            Label lblTitle = new Label
            {
                Text = title,
                AutoSize = false,
                AutoEllipsis = true,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = warning ? Theme.WarningText : Theme.PrimaryDark
            };

            Label lblDesc = new Label
            {
                Text = description,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Theme.TextPrimary
            };

            panel.Controls.Add(lblDesc);
            panel.Controls.Add(lblTitle);

            if (target.HasValue)
            {
                NavTarget destination = target.Value;
                if (!SessionManager.CanAccess(destination)) destination = NavTarget.Schedules;

                foreach (Control c in new Control[] { panel, lblTitle, lblDesc })
                {
                    c.Cursor = Cursors.Hand;
                    c.Click += (s, e) => Navigate(destination);
                }
            }

            return panel;
        }

        private int NoticeWidth()
        {
            // Reserve room for the vertical scroll bar so a horizontal one never appears.
            return Math.Max(100, flowNotices.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        }

        private void ResizeNotices()
        {
            int width = NoticeWidth();
            foreach (Control c in flowNotices.Controls)
                c.Width = width;
        }
    }
}
