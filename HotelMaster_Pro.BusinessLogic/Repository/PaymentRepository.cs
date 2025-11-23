using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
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
        public async Task<bool> ProcessMultiplePayment(List<BillingPaymentItem> items, string paymentMethod)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();

                try
                {
                    foreach (var item in items)
                    {
                        var query = new StringBuilder();
                        query.Append(@"INSERT INTO Payments (
                                        BillingID, 
                                        AmountPaid, 
                                        PaymentDate, 
                                        PaymentMethod
                                        ) 
                                      VALUES (@bid, @amt, @date, @method)");

                        SqlParameter[] sqlParameters = new SqlParameter[]
                        {
                            new SqlParameter("@bid", item.BillingID),
                            new SqlParameter("amt", item.Amount),
                            new SqlParameter("@date", DateTime.Now),
                            new SqlParameter("@method", paymentMethod)
                        };

                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), sqlParameters);


                        var query2 = new StringBuilder();
                        query2.Append("UPDATE Billing SET BillingStatus = 'Paid' WHERE BillingID = @bid");
                        SqlParameter[] sqlParameters1 = new SqlParameter[]
                        {
                            new SqlParameter("@bid", item.BillingID)
                        };
                        await dbUtil.ExecuteNonQueryAsync(query2.ToString(), sqlParameters1);
                    }
                    dbUtil.CommitTransaction();
                    return true;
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
