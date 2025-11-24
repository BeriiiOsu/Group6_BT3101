using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    internal class ReservationRepository
    {
        public async Task<DataTable> GetAllReservations()
        {
            var query = new StringBuilder();
            query.Append("SELECT * FROM vw_GetAllReservations");
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }
        public async Task<DataTable> GetOverdueCheckouts()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT * FROM vw_GetOverdueCheckouts ORDER BY CheckOutDate ASC");

                var insertQuery = new StringBuilder();
                insertQuery.AppendLine("INSERT INTO Billing VALUES( @ReservationID, @ServiceDate, @Description, @Amount, @BillingStatus ) ");
                insertQuery.AppendLine("WHERE ReservationID = @ReservationID");

                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }
        public async Task ApplyLateCheckoutCharge(int reservationId, decimal amount, int daysOverdue)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();

                try
                {
                    // check if charge already exists for today
                    var checkQuery = new StringBuilder();
                    checkQuery.Append("SELECT COUNT(*) FROM Billing ");
                    checkQuery.Append("WHERE ReservationID = @ReservationID ");
                    checkQuery.Append("AND Description LIKE 'Late Checkout Fee - Day%' ");
                    checkQuery.Append("AND CAST(ServiceDate AS DATE) = CAST(GETDATE() AS DATE)");

                    SqlParameter[] checkParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId)
                    };

                    var result = await dbUtil.ExecuteScalarAsync(checkQuery.ToString(), checkParams);
                    int existingCharges = Convert.ToInt32(result);

                    if (existingCharges > 0)
                    {
                        // charge already applied today
                        dbUtil.CommitTransaction();
                        return;
                    }

                    // apply the late checkout charge
                    var insertQuery = new StringBuilder();
                    insertQuery.Append("INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus) ");
                    insertQuery.Append("VALUES (@ReservationID, GETDATE(), @Description, @Amount, 'Unpaid')");

                    SqlParameter[] insertParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", reservationId),
                        new SqlParameter("@Description", $"Late Checkout Fee - Day {daysOverdue}"),
                        new SqlParameter("@Amount", amount)
                    };

                    await dbUtil.ExecuteNonQueryAsync(insertQuery.ToString(), insertParams);
                    dbUtil.CommitTransaction();

                    await Logs.LogTransactionAsync(
                        $"Applied late checkout charge for ReservationID {reservationId}",
                        true,
                        $"Amount: ₱{amount:N2}, Days Overdue: {daysOverdue}");
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }
        public async Task<DataTable> SearchReservations(string text)
        {
            var query = new StringBuilder();
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                query.Append("SELECT * FROM vw_GetAllReservations\n");
                query.Append("WHERE GuestName LIKE @SearchText OR RoomNumber LIKE @SearchText OR Status LIKE @SearchText");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SearchText", SqlDbType.NVarChar) { Value = "%" + text.Trim() + "%" }
                };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int currentReservationId = 0)
        {
            DataTable dataTable = new DataTable();
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@CheckInDate", checkIn),
                        new SqlParameter("@CheckOutDate", checkOut),
                        //new SqlParameter("@ExcludeReservationID", currentReservationId)
                    };

                    return await dbUtil.ExecuteStoredProcedureAsync("usp_GetRoomAvailability", parameters);
                }
                catch (Exception ex)
                {
                    await Logs.LogErrorAsync($"Stored procedure usp_GetRoomAvailability failed, using direct query: {ex.Message}");

                    var query = new StringBuilder();
                    query.Append("usp_GetAvailableRooms");

                    SqlParameter[] queryParams = new SqlParameter[]
                    {
                        new SqlParameter("@CheckInDate", checkIn),
                        new SqlParameter("@CheckOutDate", checkOut),
                        new SqlParameter("@ExcludeReservationID", currentReservationId)
                    };

                    var result = await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), queryParams);

                    await Logs.LogInformationAsync(
                        $"Retrieved {result.Rows.Count} available rooms for {checkIn:yyyy-MM-dd} to {checkOut:yyyy-MM-dd} " +
                        $"(excluding reservation #{currentReservationId})");

                    return result;
                }
            }
        }

        public async Task<int> SaveReservationDetails(ReservationModel reservationModel, string guestName)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    var query = new StringBuilder();
                    //if (reservationModel.ReservationId != 0) return;
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@GuestID", reservationModel.GuestId),
                        new SqlParameter("@CheckInDate", reservationModel.CheckInDate),
                        new SqlParameter("@CheckOutDate", reservationModel.CheckOutDate),
                        new SqlParameter("@RoomID", reservationModel.RoomId),
                        new SqlParameter("@CreatedBy", reservationModel.CreatedBy),
                        new SqlParameter("@ReservationID", SqlDbType.Int) { Direction = ParameterDirection.Output }
                    };

                    query.Append("usp_CreateReservation");
                    await dbUtil.ExecuteStoredProcedureAsync(query.ToString(), parameters);
                    dbUtil.CommitTransaction();
                    int newReservationId = Convert.ToInt32(parameters[5].Value);
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Created reservation #{newReservationId} for {guestName}");
                    MessageBox.Show($"Reservation #{newReservationId} created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return newReservationId;
                }
                catch (Exception)
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }

        public async Task<DataTable> SearchGuest(string text)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT GuestID, LastName, FirstName, Email, Phone, DateOfBirth FROM Guests\n");
                query.Append("WHERE FirstName LIKE @SearchText OR LastName LIKE @SearchText OR DateOfBirth LIKE @SearchText OR Email LIKE @SearchText OR Phone LIKE @SearchText");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SearchText", SqlDbType.NVarChar) { Value = "%" + text.Trim() + "%" }
                };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> GetAllGuest()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT GuestID, LastName, FirstName, Email, Phone, DateOfBirth FROM Guests");
                return await dbUtil.ExecuteQueryAsync(query.ToString());
            }
        }

        public async Task<DataTable> LoadAllAvailableRooms()
        {
            try
            {
                using (var dbUtil = new DatabaseUtil()) 
                {
                    await dbUtil.OpenConnectionAsync();
                    var query = new StringBuilder();
                    query.Append("SELECT * FROM vw_LoadAllAvaibleRooms ORDER BY RoomNumber ");

                    return await dbUtil.ExecuteQueryAsync(query.ToString());
                }
            }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error loading all available rooms, {ex}");
                throw;
            }
        }

        public async Task UpdateReservationStatus(string newStatus, int selectedReservationId)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                var query = new StringBuilder();
                try
                {
                    await dbUtil.OpenConnectionAsync();
                    await dbUtil.BeginTransactionAsync();

                    query.Append("UPDATE Reservations SET Status = @Status WHERE ReservationID = @ReservationID");
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Status", newStatus),
                        new SqlParameter("@ReservationID", selectedReservationId)
                    };

                    await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                    dbUtil.CommitTransaction();
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Changed reservation #{selectedReservationId} status to {newStatus}");

                    MessageBox.Show($"Reservation status updated to {newStatus}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }catch(Exception ex)
                {
                    await Logs.LogErrorAsync($"Error updating reservation status: {ex.Message}");
                    dbUtil.RollbackTransaction();
                    throw new Exception("Error updating reservation status.", ex);
                }
            }
        }

        public async Task ApplyDailyOverdueCharges()
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_ApplyDailyOverdueCharges");
                await dbUtil.ExecuteStoredProcedureNonQuery(query.ToString());
            }
        }

        public async Task<(int updatedCount, int cancelledCount)> ProcessCheckInStatusUpdates()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("usp_ProcessCheckInStatusUpdates");

                var result = await dbUtil.ExecuteStoredProcedureAsync(query.ToString());

                if (result.Rows.Count > 0)
                {
                    int updated = Convert.ToInt32(result.Rows[0]["UpdatedToAwaitingCheckIn"]);
                    int cancelled = Convert.ToInt32(result.Rows[0]["AutoCancelled"]);
                    return (updated, cancelled);
                }

                return (0, 0);
            }
        }

        public async Task<bool> CancelReservationStatus(string newStatus, int selectedReservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                var query = new StringBuilder();
                try
                {
                    await dbUtil.OpenConnectionAsync();
                    await dbUtil.BeginTransactionAsync();

                    query.Append("UPDATE Reservations SET Status = @Status WHERE ReservationID = @ReservationID");
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Status", newStatus),
                        new SqlParameter("@ReservationID", selectedReservationId)
                    };

                    await dbUtil.ExecuteNonQueryAsync(query.ToString(), parameters);
                    dbUtil.CommitTransaction();
                    return true;
                }
                catch (Exception ex)
                {
                    await Logs.LogErrorAsync($"Error updating reservation status: {ex.Message}");
                    dbUtil.RollbackTransaction();
                    throw new Exception("Error updating reservation status.", ex);
                }
            }
        }

        public async Task<DataTable> GetReservationById(int selectedReservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                var query = new StringBuilder();
                try
                {
                    await dbUtil.OpenConnectionAsync();

                    query.Append(@"SELECT 
	                                r.ReservationID,
	                                g.LastName + ', ' + g.FirstName AS 'GuestName',
                                    g.Email,
	                                rm.RoomNumber,
                                    rt.RoomTypeName,
	                                b.Amount,
                                    g.Phone,
									r.CheckInDate,
									r.CheckOutDate,
									b.Amount,
									r.Status
                                   FROM Reservations r
                                   INNER JOIN Guests g ON g.GuestID = r.GuestID
                                   INNER JOIN Rooms rm ON rm.RoomID = r.RoomID
                                   INNER JOIN RoomTypes rt ON rt.RoomTypeID = rm.RoomTypeID
                                   INNER JOIN Billing b ON b.ReservationID = r.ReservationID
                                   WHERE r.ReservationID = @ReservationID");

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", selectedReservationId)
                    };
                    return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
                } catch (Exception ex)
                {
                    await Logs.LogErrorAsync($"Error getting reservation by ID: {ex.Message}");
                    throw new Exception("Error getting reservation by ID.", ex);
                }
            }
        }

        public async Task AddCompanions(int reservationId, List<CompanionModel> companions)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    foreach (var person in companions)
                    {
                        string query = @"INSERT INTO ReservationCompanions (ReservationID, FullName, ContactNumber)
                                             VALUES (@ReservationID, @FullName, @ContactNumber)";

                        SqlParameter[] parameters = new SqlParameter[]
                        {
                                new SqlParameter("@ReservationID", reservationId),
                                new SqlParameter("@FullName", person.FullName),
                                new SqlParameter("@ContactNumber", person.ContactNumber)
                        };
                        await dbUtil.ExecuteNonQueryAsync(query, parameters);
                    }
                    dbUtil.CommitTransaction();
                }
                catch
                {
                    dbUtil.RollbackTransaction();
                    throw;
                }
            }
        }

        public async Task<DataTable> GetCompanions(int reservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT FullName, ContactNumber FROM ReservationCompanions WHERE ReservationID = @ReservationID");

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReservationID", reservationId)
                };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters); ;
            }
        }

        public async Task<DataTable> GetCompanionGuestsByReservationId(int resId)
        {
            using(var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT FullName, ContactNumber FROM ReservationCompanions WHERE ReservationID = @ReservationID");
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReservationID", resId)
                };
                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }
    }
}
