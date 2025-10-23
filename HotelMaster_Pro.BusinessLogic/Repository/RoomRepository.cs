using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class RoomRepository
    {
        public async Task<DataTable> GetAllRooms()
        {
            var query = new StringBuilder();
            query.Append("SELECT * FROM vw_GetAllRoomDetails");

            using (var dbUtil = new DatabaseUtil()) 
            {
                await dbUtil.OpenConnectionAsync();
                return await dbUtil.ExecuteQueryAsync(query.ToString()); 
            }
        }

        public async Task<int> GetActiveReservationsCount(int selectedRoomId)
        {
            var query = new StringBuilder();
            query.Append("SELECT COUNT(*) FROM Reservations\n");
            query.Append("WHERE RoomID = @RoomID AND Status IN ('Confirmed', 'CheckedIn')");
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var parameters = new SqlParameter[] {  new SqlParameter("@RoomID", SqlDbType.Int) { Value = selectedRoomId } };
                object result = await dbUtil.ExecuteScalarAsync(query.ToString(), parameters);
                return Convert.ToInt32(result);
            }
        }

        public async Task<int> SaveRoomDetails(string txtRoomNumber, string cmbRoomType, int selectedRoomId, string cmbStatus)
        {
            using (var dbUtil = new DatabaseUtil()) 
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@RoomNumber", txtRoomNumber.Trim()),
                            new SqlParameter("@RoomTypeID", cmbRoomType),
                            new SqlParameter("@Status", selectedRoomId == 0 ? "Available" : cmbStatus)
                    };

                    var query = new StringBuilder();
                    if(selectedRoomId == 0) // New room
                    {
                        query.Append("INSERT INTO Rooms (RoomNumber, RoomTypeID, Status)\n");
                        query.Append("VALUES (@RoomNumber, @RoomTypeID, @Status)");

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();

                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added new room: {txtRoomNumber.Trim()}");
                        return 1;
                    }
                    else // Update existing
                    {
                        query.Append("UPDATE Rooms SET RoomNumber = @RoomNumber,\n");
                        query.Append("RoomTypeID = @RoomTypeID, Status = @Status\n");
                        query.Append("WHERE RoomID = @RoomID");

                        Array.Resize(ref parameters, parameters.Length + 1);
                        parameters[parameters.Length - 1] = new SqlParameter("@RoomID", selectedRoomId);

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();

                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Updated room: {txtRoomNumber}");
                        return 2;
                    }

                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }

        public async Task DeleteRoomDetails(int selectedRoomId, string roomNumber)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    var query = new StringBuilder();
                    query.Append("DELETE FROM Rooms WHERE RoomID = @RoomID");
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@RoomID", selectedRoomId)
                    };
                    await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                    dbUtil.CommitTransaction();
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Deleted room: {roomNumber}");
                }
                catch
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }

        public async Task<DataTable> GetCurrentRoom(int selectedRoomId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM Rooms WHERE RoomID = @RoomID");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RoomID", selectedRoomId)
                };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> SearchRoomsAsync(string searchTxt)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllRoomDetails ");

                query.Append("WHERE RoomNumber LIKE @searchTerm ");
                query.Append("   OR Status LIKE @searchTerm");

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@searchTerm", $"%{searchTxt}%")
                };

                await dbUtil.OpenConnectionAsync();
                return await dbUtil.ExecuteQueryAsync(query.ToString(), param);
            }
        }
    }
}
