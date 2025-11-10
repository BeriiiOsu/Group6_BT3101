using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class CheckOutRepository
    {
        public async Task<DataTable> GetAllCheckOuts()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllCheckOuts ORDER BY CheckOutDate");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task ProcessCheckOut(int selectedReservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReservationID", selectedReservationId)
                };
                var query = new StringBuilder();
                query.Append("usp_CheckOut");

                await dbUtil.ExecuteStoredProcedureNonQuery(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> GetSearchCheckOuts(string text)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllCheckOuts ");
                query.Append("WHERE GuestName LIKE @SearchText OR ");
                query.Append("RoomNumber LIKE @SearchText OR ");
                query.Append("Phone LIKE @SearchText ");
                query.Append("ORDER BY CheckOutDate");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SearchText", "%" + text + "%")
                };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }
    }
}
