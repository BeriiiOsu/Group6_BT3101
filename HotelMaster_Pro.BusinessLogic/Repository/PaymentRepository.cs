using HotelMaster_Pro.Common.Utilities;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class PaymentRepository
    {
        public async Task<bool> ProcessPayment(int billingId, decimal amount, string method)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] sqlParameters = new SqlParameter[]
                {
                    new SqlParameter("@BillingID", billingId),
                    new SqlParameter("@AmountPaid", amount),
                    new SqlParameter("@PaymentMethod", method)
                };
                await dbUtil.ExecuteStoredProcedureNonQuery("usp_ProcessPayment", sqlParameters);
                return true;
            }
        }
    }
}
