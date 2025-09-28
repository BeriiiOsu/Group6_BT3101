using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class GuestRepository
    {
        private StringBuilder _query;
        private SqlTransaction _transaction;
        private SqlConnection conn;
        private string GetConnectionString() { return Properties.Settings.Default.connString; }
        public async Task<string> SaveGuest(GuestModel guest)
        {
            string result;
            using (conn = new SqlConnection(GetConnectionString()))
            {
                await conn.OpenAsync();
                using (_transaction = conn.BeginTransaction())
                {
                    _query = new StringBuilder();
                    try
                    {
                        SqlParameter[] sqlParameters = new SqlParameter[]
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
                            _query.Append("INSERT INTO Guests (FirstName, MiddleName, LastName, DateOfBirth, Sex, Address, Email, PhoneCode, Phone) ");
                            _query.Append("VALUES (@FirstName, @MiddleName, @LastName, @DateOfBirth, @Sex, @Address, @Email, @PhoneCode, @Phone);");
                            result = "Added";
                        }
                        else
                        {
                            _query.Append("UPDATE Guests SET FirstName = @FirstName, MiddleName = @MiddleName, LastName = @LastName, ");
                            _query.Append("DateOfBirth = @DateOfBirth, Sex = @Sex, Phone = @Phone, Email = @Email, Address = @Address, PhoneCode = @PhoneCode ");
                            _query.Append("WHERE GuestID = @GuestID");
                            result = "Updated";
                        }
                        using (var command = new SqlCommand(_query.ToString(), conn, _transaction))
                        {
                            command.Parameters.AddRange(sqlParameters);
                            if (guest.GuestId != 0)
                            {
                                command.Parameters.AddWithValue("@GuestID", guest.GuestId);
                            }

                            await command.ExecuteNonQueryAsync();
                            _transaction.Commit();
                            return result;
                        }

                    }
                    catch (Exception)
                    {
                        _transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task<DataTable> GetAllGuest()
        {
            DataTable guestTable;
            using (conn = new SqlConnection(Properties.Settings.Default.connString))
            {
                try
                {
                    conn.Open();
                    _query = new StringBuilder();
                    guestTable = new DataTable();
                    _query.Append("SELECT GuestID, FirstName, MiddleName, LastName, DateOfBirth, Sex, ");
                    _query.Append("Address, Email, PhoneCode, Phone ");
                    _query.Append("FROM Guests ORDER BY LastName, FirstName");
                    guestTable = await ExecuteQueryAsync(_query.ToString());
                }
                catch (Exception)
                {
                    throw;
                }
                return guestTable;
            }
        }

        private async Task<DataTable> ExecuteQueryAsync(string query, SqlParameter[] parameters = null)
        {
            var dataTable = new DataTable();
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                await conn.OpenAsync();
                using (var command = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            return dataTable;
        }


        public async Task<DataTable> SearchGuest(string v)
        {
            try
            {
                DataTable guestSearchResult = new DataTable();
                _query = new StringBuilder();
                _query.Append("SELECT GuestID, FirstName, MiddleName, LastName, DateOfBirth, Sex, ");
                _query.Append("Phone, Email, Address, PhoneCode ");
                _query.Append("FROM Guests ");
                _query.Append("WHERE FirstName LIKE @Search OR LastName LIKE @Search OR Phone LIKE @Search OR Email LIKE @Search ");
                _query.Append("ORDER BY FirstName, LastName");

                SqlParameter[] parameters = new SqlParameter[]
                {
                        new SqlParameter("@Search", "%" + v + "%")
                };

                return guestSearchResult = await ExecuteQueryAsync(_query.ToString(), parameters);

            }
            catch
            {
                //logs the error
                throw new Exception();
            }
        }

        public async Task DeleteGuest(int selectedGuestId)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                await conn.OpenAsync();
                using (var transaction = conn.BeginTransaction())
                {
                    //if you want to prevent deletion of guests with existing reservations, uncomment below
                    //var checkQuery = "SELECT COUNT(*) FROM Reservations WHERE GuestID = @GuestID";
                    //using (var checkCmd = new SqlCommand(checkQuery, conn, transaction))
                    //{
                    //    checkCmd.Parameters.AddWithValue("@GuestID", selectedGuestId);
                    //    int reservationCount = (int)await checkCmd.ExecuteScalarAsync();

                    //    if (reservationCount > 0)
                    //    {
                    //        throw new DeleteGuestException($"Cannot delete guest because they have {reservationCount} reservation(s). Please delete or reassign them first.");
                    //    }
                    //}

                    var deleteQuery = "DELETE FROM Guests WHERE GuestID = @GuestID";
                    using (var deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                    {
                        deleteCmd.Parameters.AddWithValue("@GuestID", selectedGuestId);
                        await deleteCmd.ExecuteNonQueryAsync();
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
