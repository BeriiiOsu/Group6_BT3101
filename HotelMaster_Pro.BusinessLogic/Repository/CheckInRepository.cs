using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class CheckInRepository
    {
        public async Task<DataTable> GetAllCheckIns()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllCheckIns ORDER BY CheckInDate");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task ProcessCheckIn(int reservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReservationID", reservationId)
                };

                await dbUtil.ExecuteStoredProcedureAsync("usp_CheckIn", parameters);
            }
        }

        public async Task<DataTable> GetSearchCheckIns(string text)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllCheckIns ");
                query.Append("WHERE GuestName LIKE @SearchText OR ");
                query.Append("RoomNumber LIKE @SearchText OR ");
                query.Append("Phone LIKE @SearchText ");
                query.Append("ORDER BY CheckInDate");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SearchText", "%" + text + "%")
                };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }
    }
}
