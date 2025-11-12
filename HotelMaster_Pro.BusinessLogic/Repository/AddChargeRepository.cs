using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class AddChargeRepository
    {
        public async Task<bool> AddCharge(ChargeModel cm)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                try
                {
                    var query = new StringBuilder();
                    query.Append("INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus) ");
                    query.Append("VALUES (@ReservationID, @ServiceDate, @Description, @Amount, 'Unpaid')");
                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", cm.ReservationID),
                        new SqlParameter("@ServiceDate", cm.ServiceDate),
                        new SqlParameter("@Description", cm.Description.ToString()),
                        new SqlParameter("@Amount", cm.Amount)
                    };
                    int rowsAffected = await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    await Logs.LogErrorAsync($"Failed to add charge for ReservationID {cm.ReservationID}: {ex.Message}");
                    throw;
                }
            }
        }
    }
}
