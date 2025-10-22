using HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class GuestRepository
    {
        public async Task<string> SaveGuest(GuestModel guest)
        {
            string result;
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                using (dbUtil.BeginTransactionAsync())
                {
                    var query = new StringBuilder();
                    try
                    {
                        var sqlParameters = new List<SqlParameter>
                        {
                            new SqlParameter("@FirstName", guest.FirstName.Trim()),
                            new SqlParameter("@MiddleName", string.IsNullOrWhiteSpace(guest.MiddleName) ? (object)DBNull.Value : guest.MiddleName.Trim()),
                            new SqlParameter("@LastName", guest.LastName.Trim()),
                            new SqlParameter("@DateOfBirth", guest.DateOfBirth.Value),
                            new SqlParameter("@Sex", guest.Sex.Trim()),
                            new SqlParameter("@Address", guest.Address.Trim()),
                            new SqlParameter("@Email", guest.Email.Trim()),
                            new SqlParameter("@PhoneCode", guest.PhoneCode.Trim()),
                            new SqlParameter("@Phone", guest.Phone.Trim())
                        };

                        if (guest.GuestId == 0)
                        {
                            query.Append("INSERT INTO Guests (FirstName, MiddleName, LastName, DateOfBirth, Sex, Address, Email, PhoneCode, Phone) ");
                            query.Append("VALUES (@FirstName, @MiddleName, @LastName, @DateOfBirth, @Sex, @Address, @Email, @PhoneCode, @Phone);");
                            result = "Added";
                        }
                        else
                        {
                            query.Append("UPDATE Guests SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, ");
                            query.Append("DateOfBirth = @DateOfBirth, Sex = @Sex, Phone = @Phone, Email = @Email, Address = @Address, PhoneCode = @PhoneCode ");
                            query.Append("WHERE GuestID = @GuestID");
                            sqlParameters.Add(new SqlParameter("@GuestID", guest.GuestId));
                            result = "Updated";
                        }
                        await dbUtil.ExecuteNonQueryAsync(query.ToString(), sqlParameters.ToArray());
                        dbUtil.CommitTransaction();
                        return result;
                    }
                    catch (Exception)
                    {
                        dbUtil.RollbackTransaction();
                        await Logs.LogErrorAsync("Error occurred while saving guest information.");
                        throw;
                    }
                }
            }
        }
        public async Task<DataTable> GetAllGuest()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                var query = new StringBuilder();
                query.Append("SELECT GuestID, FirstName, MiddleName, LastName, DateOfBirth, Sex, ");
                query.Append("Address, Email, PhoneCode, Phone ");
                query.Append("FROM Guests ORDER BY LastName, FirstName");

                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }
        public async Task<DataTable> SearchGuest(string searchTerm)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                try
                {
                    var query = new StringBuilder();
                    query = new StringBuilder();
                    query.Append("SELECT GuestID, FirstName, MiddleName, LastName, DateOfBirth, Sex, ");
                    query.Append("Phone, Email, Address, PhoneCode ");
                    query.Append("FROM Guests ");
                    query.Append("WHERE FirstName LIKE @Search OR LastName LIKE @Search OR Phone LIKE @Search OR Email LIKE @Search ");
                    query.Append("ORDER BY FirstName, LastName");

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Search", "%" + searchTerm + "%")
                    };

                    return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);

                }
                catch (Exception)
                {
                    await Logs.LogErrorAsync("Error occurred while searching for guests.");
                    throw;
                }
            }
        }
        public async Task DeleteGuest(int selectedGuestId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.BeginTransactionAsync();
                await dbUtil.OpenConnectionAsync();
                try
                {
                    StringBuilder checkQuery = new StringBuilder();
                    checkQuery.Append("SELECT COUNT(*) FROM Reservations WHERE GuestID = @GuestID");
                    SqlParameter[] parameter = new SqlParameter[] { new SqlParameter("@GuestID", SqlDbType.Int) { Value = selectedGuestId } };

                    int reservationCount = (int)await dbUtil.ExecuteScalarAsync(checkQuery.ToString(), parameter);

                    if (reservationCount > 0) throw new DeleteGuestException($"Cannot delete guest because they have {reservationCount} reservation(s). Please delete or reassign them first.");
                    
                    var deleteQuery = "DELETE FROM Guests WHERE GuestID = @GuestID";
                    SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@GuestID", selectedGuestId) };
                    await dbUtil.ExecuteNonQueryAsync(deleteQuery.ToString(), parameters);

                    dbUtil.CommitTransaction();
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }
        public async Task<List<string>> GetDistinctValues(string columnName)
        {
            var values = new List<string>();
            var query = new StringBuilder();

            if (columnName == "YearOfBirth")
                query.Append("SELECT DISTINCT CAST(YEAR(DateOfBirth) AS NVARCHAR(4)) AS YearOfBirth FROM Guests WHERE DateOfBirth IS NOT NULL ORDER BY YearOfBirth DESC");
            else
                query.Append($"SELECT DISTINCT {columnName} FROM Guests WHERE {columnName} IS NOT NULL AND {columnName} <> ''");

            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                DataTable resultTable = await dbUtil.ExecuteQueryAsync(query.ToString());
                return resultTable.AsEnumerable().Select(row => row[columnName].ToString()).ToList();
            }
        }
        public async Task<DataTable> GetGuestsFiltered(string columnName, string filterValue)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                string procedureName = "sp_GetGuestsByFilter";

                var parameters = new SqlParameter[]
                {
                new SqlParameter("@ColumnName", columnName),
                new SqlParameter("@FilterValue", filterValue)
                };

                return await dbUtil.ExecuteStoredProcedureAsync(procedureName, parameters);
            }
        }

        public async Task<DataTable> GetGuestsByCustomFilter(string query, List<SqlParameter> parameters)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                SqlParameter[] sqlParameters = parameters.ToArray();
                return await dbUtil.ExecuteQueryAsync(query, sqlParameters);
            }
        }
    }
}
