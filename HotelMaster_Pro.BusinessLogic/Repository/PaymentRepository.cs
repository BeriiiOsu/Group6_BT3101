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
        public async Task<bool> ProcessPayment(int billingId, decimal amount, string method, Cursor cursor, string referenceNo)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] sqlParameters = new SqlParameter[]
                {
                    new SqlParameter("@BillingID", billingId),
                    new SqlParameter("@AmountPaid", amount),
                    new SqlParameter("@PaymentMethod", method),
                    new SqlParameter("@ReferenceNumber", referenceNo)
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

                string roomNumber = "N/A";
                string status = "Confirmed";
                string createdBy = SessionManager.CurrentUser?.fullname ?? "System";
                string nights = (checkOutDate - checkInDate).Days.ToString();
                DataTable companions = null;

                try
                {
                    SqlParameter[] resParams = { new SqlParameter("@ReservationID", reservationId) };
                    DataTable resDetails = await dbUtil.ExecuteStoredProcedureAsync("usp_GetReservationDetails", resParams);

                    if (resDetails != null && resDetails.Rows.Count > 0)
                    {
                        if (resDetails.Columns.Contains("RoomNumber"))
                            roomNumber = resDetails.Rows[0]["RoomNumber"].ToString();
                        if (resDetails.Columns.Contains("Status"))
                            status = resDetails.Rows[0]["Status"].ToString();
                    }

                    SqlParameter[] compParams = { new SqlParameter("@ReservationID", reservationId) };
                    companions = await dbUtil.ExecuteStoredProcedureAsync("usp_GetCompanionGuestsByReservationId", compParams);
                }
                catch (Exception)
                {
                }
                string totalAmountStr = totalAmount.ToString("C2", new System.Globalization.CultureInfo("fil-PH"));
                string checkInStr = checkInDate.ToString("MMMM dd, yyyy hh:mm tt");
                string checkOutStr = checkOutDate.ToString("MMMM dd, yyyy hh:mm tt");


                string pdfPath = await Functions.ExportReservationToPdf(
                    reservationId,
                    guestName,
                    roomNumber,
                    roomType,
                    checkInStr,
                    checkOutStr,
                    nights,
                    totalAmountStr,
                    status,
                    createdBy,
                    companions,
                    false
                );

                await Functions.SendPaymentConfirmationEmail(
                    email,
                    reservationId,
                    guestName,
                    checkInDate,
                    checkOutDate,
                    roomType,
                    totalAmount,
                    cursor,
                    numberOfGuests,
                    pdfPath
                );
            }
        }

        public async Task<bool> ProcessMultiplePayment(List<BillingPaymentItem> items, string paymentMethod, Cursor cursor, string referenceNo)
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
                            new SqlParameter("@method", paymentMethod),
                            new SqlParameter("@ref", referenceNo)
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
