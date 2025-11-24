using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class PaymentRepository
    {
        public async Task<bool> ProcessPayment(int billingId, decimal amount, string method, Cursor cursor)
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

                // sends an email if first time reserving/paying a room
                await ProcessPaymentEmailSender(dbUtil, billingId, cursor);
                return true;
            }
        }

        private async Task ProcessPaymentEmailSender(DatabaseUtil dbUtil, int billingId, Cursor cursor)
        {
            var query = new StringBuilder();
            query.Append("usp_GetDetailsForEmail");

            SqlParameter[] paramId = new SqlParameter[]
            {
                    new SqlParameter("@BillingID", billingId)
            };

            DataTable table = await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), paramId);
            if (table.Rows.Count == 1)
            {
                DataRow row = table.Rows[0];

                string email = row["Email"].ToString();
                int reservationId = Convert.ToInt32(row["ReservationID"]);
                string guestName = row["GuestName"].ToString();
                DateTime checkInDate = Convert.ToDateTime(row["CheckInDate"]);
                DateTime checkOutDate = Convert.ToDateTime(row["CheckOutDate"]);
                string roomType = row["RoomTypeName"].ToString();
                decimal totalAmount = Convert.ToDecimal(row["Amount"]);
                int numberOfGuests = Convert.ToInt32(row["NumberOfCompanions"]) + 1;
                // Call email service to send confirmation email
                await Functions.SendPaymentConfirmationEmail(email, reservationId, guestName, checkInDate, checkOutDate, roomType, totalAmount, cursor, numberOfGuests);
            }
        }

        public async Task<bool> ProcessMultiplePayment(List<BillingPaymentItem> items, string paymentMethod, Cursor cursor)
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
                        query.Append("usp_ProcessMultiplePayments");

                        SqlParameter[] sqlParameters = new SqlParameter[]
                        {
                            new SqlParameter("@bid", item.BillingID),
                            new SqlParameter("amt", item.Amount),
                            new SqlParameter("@date", DateTime.Now),
                            new SqlParameter("@method", paymentMethod)
                        };

                        await dbUtil.ExecuteStoredProcedureNonQuery(query.ToString(), sqlParameters);
                        await ProcessPaymentEmailSender(dbUtil, item.BillingID, cursor);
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
