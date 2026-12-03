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
        }

        public static bool IsAdmin() =>
            CurrentUser != null && CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        public static bool IsRegistrar() =>
            CurrentUser != null && CurrentUser.Role.Equals("Registrar", StringComparison.OrdinalIgnoreCase);

        public static bool IsFaculty() =>
            CurrentUser != null && CurrentUser.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase);
    }
}