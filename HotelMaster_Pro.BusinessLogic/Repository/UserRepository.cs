using HotelMaster_Pro.Model;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Text;
using System.Data;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class UserRepository
    {

        public async Task<UserModel> ValidateUser(string username, string password)
        {
            try
            {
                UserModel user = null;
                using (var dbUtil = new DatabaseUtil())
                {
                    await dbUtil.OpenConnectionAsync();
                    var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@username", username),
                        new SqlParameter("@password", password)
                    };

                    var result = await dbUtil.ExecuteStoredProcedureAsync("usp_AuthenticateUser", parameters.ToArray());

                    if (result.Rows.Count > 0)
                    {
                        var row = result.Rows[0];
                        user = new UserModel
                        {
                            userId = Convert.ToInt32(row["UserID"]),
                            username = row["Username"].ToString(),
                            fullname = row["FullName"].ToString(),
                            role = row["Role"].ToString(),
                            isActive = Convert.ToBoolean(row["IsActive"]),
                            CreationDate = Convert.ToDateTime(row["CreatedDate"])
                        };
                    }
                }
                return user;
            }
            catch (Exception)
            {
                await Logs.LogErrorAsync("Error occurred while validating user.");
                return null;
            }
        }

        public async Task<string> SaveUser(UserModel newUser, string text)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    if (newUser.userId == 0)
                    {
                        //CREATE USER
                        var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Username", EncryptionHelper.EncryptText(newUser.username)),
                    new SqlParameter("@Password", text),
                    new SqlParameter("@FullName", newUser.fullname),
                    new SqlParameter("@Role", newUser.role)
                };

                        await dbUtil.ExecuteStoredProcedureNonQuery("usp_AddUser", parameters.ToArray());
                        dbUtil.CommitTransaction();
                        return "Added";
                    }
                    else
                    {
                        //UPDATE USER
                        var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UserID", newUser.userId),
                    new SqlParameter("@Username", newUser.username),
                    new SqlParameter("@Password", text),
                    new SqlParameter("@FullName", newUser.fullname),
                    new SqlParameter("@Role", newUser.role),
                    new SqlParameter("@IsActive", newUser.isActive)
                };

                        await dbUtil.ExecuteStoredProcedureNonQuery("usp_UpdateUser", parameters.ToArray());
                        dbUtil.CommitTransaction();
                        return "Updated";
                    }
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync("Error occurred while saving user.");
                    throw;
                }
            }
        }

        public async Task<DataTable> GetAllUsers()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                try
                {
                    var query = new StringBuilder();
                    query.Append("SELECT * FROM Users");
                    return await dbUtil.ExecuteQueryAsync(query.ToString());
                }
                catch (Exception)
                {
                    await Logs.LogErrorAsync("Error occurred while retrieving all users.");
                    throw;
                }
            }
        }

        public async Task<DataTable> SearchUsers(string searchTerm)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                try
                {
                    var query = new StringBuilder();
                    query.Append("SELECT * FROM Users ");
                    query.Append("WHERE Username LIKE @searchTerm ");
                    query.Append("OR FullName LIKE @searchTerm ");
                    query.Append("OR Role LIKE @searchTerm");

                    var parameters = new List<SqlParameter>
            {
                new SqlParameter("@searchTerm", $"%{searchTerm}%")
            };

                    return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters.ToArray());
                }
                catch (Exception)
                {
                    await Logs.LogErrorAsync($"Error occurred while searching users with term: {searchTerm}.");
                    throw;
                }
            }
        }

        public async Task DeleteUser(int selectedUserId)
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
                     new SqlParameter("@UserID", selectedUserId)
                 };
                    query.Append("DELETE FROM Users WHERE UserID = @UserID");
                    await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters.ToArray());
                    dbUtil.CommitTransaction();
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync($"Error occurred while deleting user with ID: {selectedUserId}.");
                    throw;
                }
            }
        }
    }
}