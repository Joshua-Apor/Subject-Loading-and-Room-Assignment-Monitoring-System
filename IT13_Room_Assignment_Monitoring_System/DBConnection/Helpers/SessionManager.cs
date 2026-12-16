
using IT13_Room_Assignment_Monitoring_System.Models;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using System;

namespace IT13_Room_Assignment_Monitoring_System
{
    public static class SessionManager
    {
        public static User CurrentUser { get; private set; }
        public static UserProfile CurrentProfile { get; private set; }
        public static int SelectedSemID { get; private set; }
        public static string SelectedSemesterLabel { get; private set; }
        public static bool IsViewingHistoricalSemester { get; private set; }
        public static event EventHandler AcademicSemesterChanged;

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Login(User user, UserProfile profile = null)
        {
            CurrentUser = user;
            CurrentProfile = profile;
        }

        public static void Logout()
        {
            CurrentUser = null;
            CurrentProfile = null;
            SelectedSemID = 0;
            SelectedSemesterLabel = null;
            IsViewingHistoricalSemester = false;
            AcademicSemesterChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void ViewAcademicSemester(int semID, string label, bool isCurrent)
        {
            SelectedSemID = semID;
            SelectedSemesterLabel = label;
            IsViewingHistoricalSemester = !isCurrent;
            AcademicSemesterChanged?.Invoke(null, EventArgs.Empty);
        }

        public static bool IsAdmin() =>
            CurrentUser != null &&
            CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        public static bool IsRegistrar() =>
            CurrentUser != null &&
            CurrentUser.Role.Equals("Registrar", StringComparison.OrdinalIgnoreCase);

        public static bool IsFaculty() =>
            CurrentUser != null &&
            CurrentUser.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase);

        // Role-based access control
        public static bool CanAccess(NavTarget target)
        {
            if (!IsLoggedIn)
                return false;

            switch (target)
            {
                case NavTarget.Dashboard:
                case NavTarget.Schedules:
                case NavTarget.Profile:
                case NavTarget.AllSchedules:
                    return true;

                case NavTarget.FacultySchedule:
                    return IsFaculty();

                // Room availability is not shown to faculty accounts; they
                // view their teaching schedule from their profile instead.
                case NavTarget.Rooms:
                    return !IsFaculty();

                case NavTarget.Subjects:
                    return IsAdmin();

                case NavTarget.SubjectOfferings:
                case NavTarget.FacultyLoading:
                case NavTarget.Reports:
                    return IsAdmin() || IsRegistrar();

                case NavTarget.SemHistory:
                    return IsAdmin() || IsRegistrar() || IsFaculty();

                case NavTarget.Users:
                    return IsAdmin();

                default:
                    return false;
            }
        }
    }
}
