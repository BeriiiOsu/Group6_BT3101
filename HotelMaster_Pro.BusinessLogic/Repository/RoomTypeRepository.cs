using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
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
            query.Append("SELECT * FROM vw_GetAllRoomTypes ORDER BY RoomTypeName");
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
        public async Task<int> SaveRoomTypeDetails(RoomTypeModel roomTypeModel)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                try
                {
                    await dbUtil.OpenConnectionAsync();
                    await dbUtil.BeginTransactionAsync();

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@RoomTypeName", roomTypeModel.RoomTypeName),
                        new SqlParameter("@Description", roomTypeModel.Description),
                        new SqlParameter("@PricePerNight", roomTypeModel.PricePerNight),
                        new SqlParameter("@MaxOccupancy", roomTypeModel.MaxOccupancy),
                        new SqlParameter("@NumberOfBeds", roomTypeModel.NumberOfBeds)
                    };
                    var query = new StringBuilder();
                    if (roomTypeModel.RoomTypeID == 0) // New type
                    {
                        query.Append("INSERT INTO RoomTypes (RoomTypeName, Description, PricePerNight, MaxOccupancy, NumberOfBeds)\n");
                        query.Append("VALUES (@RoomTypeName, @Description, @PricePerNight, @MaxOccupancy, @NumberOfBeds)");

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();

                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                                $"Added new room type: {roomTypeModel.RoomTypeName}");
                        return 1;
                    }
                    else // Update existing
                    {
                        query.Append("UPDATE RoomTypes SET RoomTypeName = @RoomTypeName,\n");
                        query.Append("Description = @Description, PricePerNight = @PricePerNight,\n");
                        query.Append("MaxOccupancy = @MaxOccupancy, NumberOfBeds = @NumberOfBeds\n");
                        query.Append("WHERE RoomTypeID = @RoomTypeID\n");

                        Array.Resize(ref parameters, parameters.Length + 1);
                        parameters[parameters.Length - 1] = new SqlParameter("@RoomTypeID", roomTypeModel.RoomTypeID);

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                        dbUtil.CommitTransaction();
                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username,
                                $"Updated room type: {roomTypeModel.RoomTypeName}");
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
