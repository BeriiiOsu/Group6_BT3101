using HotelMaster_Pro.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                queryCheckIn.Append("SELECT COUNT(*) FROM Reservations WHERE CAST(CheckInDate AS DATE) = CAST(GETDATE() AS DATE) AND Status IN ('Confirmed', 'Pending')");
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
                query.Append(@"
                        SELECT TOP 10
                            r.ReservationID,
                            g.FirstName + ' ' + g.LastName AS GuestName,
                            rm.RoomNumber,
                            rt.RoomTypeName,
                            r.CheckInDate,
                            r.CheckOutDate,
                            r.Status,
                            DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights
                        FROM Reservations r
                        INNER JOIN Guests g ON r.GuestID = g.GuestID
                        INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
                        INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID");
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
                query.Append(@"
                        SELECT r.ReservationID,
                               rm.RoomNumber,
                               rt.RoomTypeName,
                               g.FirstName + ' ' + g.LastName AS GuestName,
                               r.Status,
                               r.CheckInDate,
                               r.CheckOutDate,
                               DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights
                        FROM Reservations r
                        INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
                        INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID
                        INNER JOIN Guests g ON r.GuestID = g.GuestID
                        WHERE @SelectedDate >= CAST(r.CheckInDate AS DATE)
                          AND @SelectedDate < CAST(r.CheckOutDate AS DATE)
                          AND r.Status IN ('Confirmed', 'CheckedIn', 'Checked-In', 'Pending')
                        ORDER BY rm.RoomNumber");

                var parameters = new System.Data.SqlClient.SqlParameter[]
                {
                        new System.Data.SqlClient.SqlParameter("@SelectedDate", selectedDate.Date)
                };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }
    }
}
