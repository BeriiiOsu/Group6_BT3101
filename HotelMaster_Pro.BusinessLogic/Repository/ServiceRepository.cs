using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class ServiceRepository
    {
        public async Task<DataTable> GetAllServices()
        {
           using (var dbUtil = new DatabaseUtil())
           {
               await dbUtil.OpenConnectionAsync();
               try
               {
                    var query = new StringBuilder();
                    query.Append("SELECT * FROM Services");
                    return await dbUtil.ExecuteQueryAsync(query.ToString());
                }
               catch (Exception)
               {
                   await Logs.LogErrorAsync("Error occurred while retrieving all services.");
                   throw;
               }
            }
        }

        public async Task<DataTable> SearchServicesByName(string searchTerm)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                try
                {
                    var query = new StringBuilder();
                    query.Append("SELECT * FROM Services ");
                    query.Append("WHERE ServiceName LIKE @SearchTerm ");
                    query.Append("OR ServiceCategory LIKE @SearchTerm ");
                    query.Append("OR Price LIKE @SearchTerm ");
                    var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@SearchTerm", $"%{searchTerm}%")
                    };
                    return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters.ToArray());
                }
                catch (Exception)
                {
                    await Logs.LogErrorAsync("Error occurred while searching services by name.");
                    throw;
                }
            }
        }

        public async Task DeleteService(int selectedServiceId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    var query = new StringBuilder();
                    var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@ServiceID", selectedServiceId)
                    };
                    query.Append("DELETE FROM Services WHERE ServiceID = @ServiceID");
                    await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters.ToArray());
                    dbUtil.CommitTransaction();
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync($"Error occurred while deleting service with ID: {selectedServiceId}.");
                    throw;
                }
            }
        }

        public async Task<string> SaveService(ServiceModel newService)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    if(newService.ServiceID == 0)
                    {
                        //CREATE SERVICE
                        var parameters = new List<SqlParameter>
                        {
                            new SqlParameter("@ServiceName", newService.ServiceName),
                            new SqlParameter("@ServiceCategory", newService.ServiceCategory),
                            new SqlParameter("@Description", newService.Description),
                            new SqlParameter("@Price", newService.Price),
                            new SqlParameter("@ServiceStatus", newService.ServiceStatus)
                        };
                        await dbUtil.ExecuteStoredProcedureNonQuery("usp_AddService", parameters.ToArray());
                        dbUtil.CommitTransaction();
                        return "Added";
                    }
                    else
                    {
                        //UPDATE SERVICE
                        var parameters = new List<SqlParameter>
                        {
                            new SqlParameter("@ServiceID", newService.ServiceID),
                            new SqlParameter("@ServiceName", newService.ServiceName),
                            new SqlParameter("@ServiceCategory", newService.ServiceCategory),
                            new SqlParameter("@Description", newService.Description),
                            new SqlParameter("@Price", newService.Price),
                            new SqlParameter("@ServiceStatus", newService.ServiceStatus)
                        };
                        await dbUtil.ExecuteStoredProcedureNonQuery("usp_UpdateService", parameters.ToArray());
                        dbUtil.CommitTransaction();
                        return "Updated";
                    }
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync("Error occurred while saving service.");
                    throw;
                }
            }
        }
    }
}
