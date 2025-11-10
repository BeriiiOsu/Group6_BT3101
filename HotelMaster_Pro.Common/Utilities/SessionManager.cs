using HotelMaster_Pro.Model;
using System;
using System.Threading.Tasks;

namespace HotelMaster_Pro.Common.Utilities
{
    public class SessionManager
    {
        public static UserModel CurrentUser { get; private set; }
        public static DateTime LoginTime { get; private set; }
        public static bool IsLoggedIn { get { return CurrentUser != null; } }

        public static async Task StartSessionAsync(UserModel user)
        {
            CurrentUser = user;
            LoginTime = DateTime.Now;
            await Logs.LogUserActivityAsync(user.username, "Logged in");
        }
        public static async Task EndSession()
        {
            if (CurrentUser != null)
            {
                await Logs.LogUserActivityAsync(CurrentUser.username, $"Logged out after {GetSessionDuration()}");
                CurrentUser = null;
            }
        }
        public static string GetSessionDuration()
        {
            if (!IsLoggedIn) return "0 minutes";

            TimeSpan duration = DateTime.Now - LoginTime;
            if (duration.TotalHours >= 1)
            {
                return $"{(int)duration.TotalHours} hours {duration.Minutes} minutes";
            }
            return $"{(int)duration.TotalMinutes} minutes";
        }
        public static bool HasPermission(string permission)
        {
            if (!IsLoggedIn) return false;

            // Admin has all permissions
            if (CurrentUser.role == "Admin") return true;

            // Check specific permissions for FrontDesk role
            switch (permission)
            {
                case "ManageGuests":
                case "ManageReservations":
                case "CheckInOut":
                case "ViewBilling":
                case "AddServices":
                    return CurrentUser.role == "FrontDesk";
                case "ManageRooms":
                case "ManageRoomTypes":
                case "ManageUsers":
                case "ProcessPayments":
                case "ViewReports":
                case "ViewCreatedBy":
                    return CurrentUser.role == "Admin";
                default:
                    return false;
            }
        }
    }
}
