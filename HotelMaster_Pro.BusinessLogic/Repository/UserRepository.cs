using HotelMaster_Pro.Model;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class UserRepository
    {
        private StringBuilder _query;
        public UserModel ValidateUser(string username, string password)
        {
            try
            {
                UserModel user = new UserModel();
                using (SqlConnection conn = new SqlConnection(Properties.Settings.Default.connString))
                {
                    conn.Open();
                    _query = new StringBuilder();
                    _query.Append("SELECT * FROM [dbo].[Users] WITH(NOLOCK) WHERE Username = @username AND Password = @password");
                    SqlCommand sqlCommand = new SqlCommand(_query.ToString(), conn);
                    sqlCommand.Parameters.AddWithValue("@username", username);
                    sqlCommand.Parameters.AddWithValue("@password", password);

                    SqlDataAdapter adpt = new SqlDataAdapter(sqlCommand);
                    DataTable dt = new DataTable();
                    adpt.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        user = new UserModel
                        {
                            userId = Convert.ToInt32(dt.Rows[0]["UserID"]),
                            username = dt.Rows[0]["Username"].ToString(),
                            password = dt.Rows[0]["Password"].ToString(),
                            fullname = dt.Rows[0]["FullName"].ToString(),
                            role = dt.Rows[0]["Role"].ToString(),
                            isActive = Convert.ToBoolean(dt.Rows[0]["IsActive"]),
                            CreationDate = Convert.ToDateTime(dt.Rows[0]["CreatedDate"])
                        };
                        return user;
                    }
                }


            }
            catch (Exception ex)
            {
                // logs the error in the file log
            }
            return null;
        }
    }
}
