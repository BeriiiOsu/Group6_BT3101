using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class AddServiceChargeRepository
    {
        public async Task<DataTable> GetServices()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM Services WHERE ServiceStatus = 'Available' ORDER BY ServiceName");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task<int> AddService(AddServiceModel addServiceModel)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReservationID", addServiceModel.ReservationId),
                    new SqlParameter("@ServiceID", addServiceModel.ServiceId),
                    new SqlParameter("@ServiceDate", addServiceModel.ServiceDate),
                    new SqlParameter("@Quantity", addServiceModel.Quantity)
                };
                return await dbUtil.ExecuteStoredProcedureNonQuery("usp_AddServiceToReservation", parameters);
            }
        }
    }
}
