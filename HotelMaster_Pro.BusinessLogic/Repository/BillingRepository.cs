using HotelMaster_Pro.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
                query.Append(@"SELECT g.FirstName + ' ' + g.LastName AS GuestName,
                               rm.RoomNumber,
                               r.CheckInDate,
                               r.CheckOutDate,
                               r.Status
                        FROM Reservations r
                        INNER JOIN Guests g ON r.GuestID = g.GuestID
                        INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
                        WHERE r.ReservationID = @ReservationID 
                        ORDER BY ReservationID DESC");

                SqlParameter[] resParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), resParams);
            }
        }

        public async Task<DataTable> GetBillingItems(int reservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append(@"SELECT BillingID,
                               ServiceDate,
                               Description,
                               Amount,
                               BillingStatus
                        FROM Billing
                        WHERE ReservationID = @ReservationID
                        ORDER BY ServiceDate, BillingID");

                SqlParameter[] billingParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), billingParams);
            }
        }

        internal async Task<DataTable> GetPaymentHistory(int reservationId)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append(@"SELECT p.PaymentID,
                               p.PaymentDate,
                               b.Description AS BillingItem,
                               p.AmountPaid,
                               p.PaymentMethod
                        FROM Payments p
                        INNER JOIN Billing b ON p.BillingID = b.BillingID
                        WHERE b.ReservationID = @ReservationID
                        ORDER BY p.PaymentDate DESC");
                SqlParameter[] paymentParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), paymentParams);
            }
        }
    }
}
