using HotelMaster_Pro.Model;
using HotelMaster_Pro.UI.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class UserRepository
    {

        public async Task<UserModel> ValidateUser(string username, string password)
        {
            try
            {
                UserModel user = new UserModel();
                using (var dbUtil = new DatabaseUtil())
                {
                    await dbUtil.OpenConnectionAsync();
                    var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@username", username),
                        new SqlParameter("@password", password)
                    };

                    var result = await dbUtil.ExecuteStoredProcedureAsync("sp_AuthenticateUser", parameters.ToArray());

                    if(result.Rows.Count > 0)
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
                        return user;
                    }

                    
                    //SqlDataAdapter adpt = new SqlDataAdapter(sqlCommand);
                    //DataTable dt = new DataTable();
                    //adpt.Fill(dt);
                    //if (dt.Rows.Count > 0)
                    //{
                    //    user = new UserModel
                    //    {
                    //        userId = Convert.ToInt32(dt.Rows[0]["UserID"]),
                    //        username = dt.Rows[0]["Username"].ToString(),
                    //        password = dt.Rows[0]["Password"].ToString(),
                    //        fullname = dt.Rows[0]["FullName"].ToString(),
                    //        role = dt.Rows[0]["Role"].ToString(),
                    //        isActive = Convert.ToBoolean(dt.Rows[0]["IsActive"]),
                    //        CreationDate = Convert.ToDateTime(dt.Rows[0]["CreatedDate"])
                    //    };
                    //    return user;
                    //}
                }
            }
            catch (Exception)
            {
                // logs the error in the file log
            }
            return null;
        }
    }
}
