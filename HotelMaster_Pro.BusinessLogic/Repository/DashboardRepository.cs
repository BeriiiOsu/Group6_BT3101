using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class DashboardRepository
    {
        public async Task<DataTable> GetAvailableRooms()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var queryRooms = new StringBuilder();
                queryRooms.Append("SELECT * FROM vw_AvailableRooms");
                return await dbUtil.ExecuteQueryAsync(queryRooms.ToString());
            }
        }

        public async Task<object> GetGuestCount()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var queryGuest = new StringBuilder();
                queryGuest.Append("SELECT COUNT(*) FROM Guests");
                return await dbUtil.ExecuteScalarAsync(queryGuest.ToString());
            }
        }

        public async Task<object> GetPendingReservationsCount()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var queryPending = new StringBuilder();
                queryPending.Append("SELECT COUNT(*) FROM Reservations WHERE Status = 'Pending'");
                return await dbUtil.ExecuteScalarAsync(queryPending.ToString());
            }
        }

        public async Task<object> GetTodayCheckInsCount()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var queryCheckIn = new StringBuilder();
                queryCheckIn.Append("SELECT COUNT(*) FROM Reservations WHERE CAST(CheckInDate AS DATE) = CAST(GETDATE() AS DATE) AND Status IN ('Confirmed', 'Pending', 'AwaitingCheckIn')");
                return await dbUtil.ExecuteScalarAsync(queryCheckIn.ToString());
            }
        }

        public async Task<object> GetTodayCheckOutsCount()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var queryCheckOut = new StringBuilder();
                queryCheckOut.Append("SELECT COUNT(*) FROM Reservations WHERE CAST(CheckOutDate AS DATE) = CAST(GETDATE() AS DATE) AND Status IN ('CheckedIn', 'Checked-In')");
                return await dbUtil.ExecuteScalarAsync(queryCheckOut.ToString());
            }
        }

        public async Task<DataTable> LoadRecentReservations()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_LoadRecentReservations");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task<DataTable> LoadReservationCalendar()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_ReservationCalendar ORDER BY CheckInDate");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task<DataTable> LoadOccupiedRoomsForDate(DateTime selectedDate)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                var query = new StringBuilder();
                query.Append("usp_LoadOccupiedRoomsForDate");

                var parameters = new SqlParameter[]
                {
                        new SqlParameter("@SelectedDate", selectedDate.Date)
                };
                return await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> GetAvailableRoomsForDate(DateTime selectedDate)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_GetAvailableRoomsForDate");
                var parameters = new SqlParameter[]
                {
                        new SqlParameter("@SelectedDate", selectedDate.Date)
                };
                return await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), parameters);
            }
        }
    }
}
