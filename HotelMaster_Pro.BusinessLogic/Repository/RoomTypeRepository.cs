using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class RoomTypeRepository
    {
        public async Task<DataTable> GetAllRoomsTypes()
        {
            var query = new StringBuilder();
            query.Append("SELECT RoomTypeID, RoomTypeName, Description,\n");
            query.Append("PricePerNight, MaxOccupancy\n");
            query.Append("FROM RoomTypes ORDER BY RoomTypeName");
            using (var dbUtil = new DatabaseUtil()) 
            {
                await dbUtil.OpenConnectionAsync();
                return await dbUtil.ExecuteQueryAsync(query.ToString()); 
            }
        }

        public async Task<DataTable> GetAllRoomType_ID()
        {
            var query = new StringBuilder();
            query.Append("SELECT RoomTypeID, RoomTypeName FROM RoomTypes ORDER BY RoomTypeName");
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }
        public async Task<int> SaveRoomTypeDetails(int selectedRoomTypeId, string txtTypeName, string txtDescription, decimal numPricePerNight, int numMaxOccupancy)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                try
                {
                    await dbUtil.OpenConnectionAsync();
                    await dbUtil.BeginTransactionAsync();

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@RoomTypeName", txtTypeName),
                        new SqlParameter("@Description", txtDescription),
                        new SqlParameter("@PricePerNight", numPricePerNight),
                        new SqlParameter("@MaxOccupancy", numMaxOccupancy)
                    };
                    var query = new StringBuilder();
                    if (selectedRoomTypeId == 0) // New type
                    {
                        query.Append("INSERT INTO RoomTypes (RoomTypeName, Description, PricePerNight, MaxOccupancy)\n");
                        query.Append("VALUES (@RoomTypeName, @Description, @PricePerNight, @MaxOccupancy)");

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();

                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                                $"Added new room type: {txtTypeName}");
                        return 1;
                    }
                    else // Update existing
                    {
                        query.Append("UPDATE RoomTypes SET RoomTypeName = @RoomTypeName,\n");
                        query.Append("Description = @Description, PricePerNight = @PricePerNight,\n");
                        query.Append("MaxOccupancy = @MaxOccupancy\n");
                        query.Append("WHERE RoomTypeID = @RoomTypeID\n");

                        Array.Resize(ref parameters, parameters.Length + 1);
                        parameters[parameters.Length - 1] = new SqlParameter("@RoomTypeID", selectedRoomTypeId);

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();
                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                                $"Updated room type: {txtTypeName}");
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

        public async Task DeleteRoomType(int selectedRoomTypeId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT COUNT(*) FROM Rooms WHERE RoomTypeID = @RoomTypeID");
                SqlParameter[] parameters = new SqlParameter[]
                {
                        new SqlParameter("@RoomTypeID", selectedRoomTypeId)
                };
                int roomCount = Convert.ToInt32(await dbUtil.ExecuteScalarAsync(query.ToString(), parameters));
                if (roomCount > 0) throw new InvalidOperationException($"Cannot delete this room type because it is assigned to {roomCount} room(s).");

                await dbUtil.BeginTransactionAsync();
                try
                {
                    var deleteQuery = new StringBuilder();
                    deleteQuery.Append("DELETE FROM RoomTypes WHERE RoomTypeID = @RoomTypeID");
                    SqlParameter[] deleteParams = new SqlParameter[]
                    {
                            new SqlParameter("@RoomTypeID", selectedRoomTypeId)
                    };
                    await dbUtil.ExecuteNonQueryAsync(deleteQuery.ToString(), deleteParams);
                    dbUtil.CommitTransaction();

                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                            $"Deleted room type ID: {selectedRoomTypeId}");
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }
    }
}
