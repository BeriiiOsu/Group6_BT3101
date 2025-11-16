using HotelMaster_Pro.Common.Utilities;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class BillingRepository
    {
        public async Task<DataTable> GetAllActiveReservations()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllActiveReservations ORDER BY ReservationID DESC");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }
        public async Task<DataTable> GetAllAvailableReservation()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetAllAvailableReservation ORDER BY ReservationID DESC");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task<DataTable> GetReservationDetails(int reservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_GetReservationDetails");
                SqlParameter[] resParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };

                return await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), resParams);
            }
        }

        public async Task<DataTable> GetBillingItems(int reservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_GetBillingItems");

                SqlParameter[] billingParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };

                return await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), billingParams);
            }
        }

        public async Task<DataTable> GetPaymentHistory(int reservationId)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_GetPaymentHistory");
                SqlParameter[] paymentParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };
                return await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), paymentParams);
            }
        }
    }
}
