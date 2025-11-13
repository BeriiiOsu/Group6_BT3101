using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Data.SqlClient;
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
                query.Append("SELECT r.ReservationID, g.FirstName + ' ' + g.LastName AS GuestName, ");
                query.Append("rm.RoomNumber, rt.RoomTypeName, rt.PricePerNight, ");
                query.Append("r.CheckInDate, r.CheckOutDate, ");
                query.Append("DATEDIFF(DAY, r.CheckOutDate, GETDATE()) AS DaysOverdue, ");
                query.Append("rt.PricePerNight * DATEDIFF(DAY, r.CheckOutDate, GETDATE()) AS OverdueCharges ");
                query.Append("FROM Reservations r ");
                query.Append("INNER JOIN Guests g ON r.GuestID = g.GuestID ");
                query.Append("INNER JOIN Rooms rm ON r.RoomID = rm.RoomID ");
                query.Append("INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID ");
                query.Append("WHERE r.Status = 'CheckedIn' ");
                query.Append("AND CAST(r.CheckOutDate AS DATE) < CAST(GETDATE() AS DATE) ");
                query.Append("ORDER BY r.CheckOutDate ASC");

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
                        new SqlParameter("@ExcludeReservationID", currentReservationId)
                    };

                    return await dbUtil.ExecuteStoredProcedureAsync("usp_GetRoomAvailability", parameters);
                }
                catch (Exception ex)
                {
                    await Logs.LogErrorAsync($"Stored procedure usp_GetRoomAvailability failed, using direct query: {ex.Message}");

                    var query = new StringBuilder();
                    query.Append("SELECT r.RoomID, r.RoomNumber, rt.RoomTypeName, rt.PricePerNight, rt.MaxOccupancy \n");
                    query.Append("FROM Rooms r \n");
                    query.Append("INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID \n");
                    query.Append("WHERE r.Status = 'Available' \n");
                    query.Append("AND r.RoomID NOT IN ( \n");
                    query.Append("     SELECT res.RoomID  \n");
                    query.Append("     FROM Reservations res \n");
                    query.Append("     WHERE res.Status IN ('Confirmed', 'Checked-In', 'Pending') \n");
                    query.Append("     AND res.ReservationID != @ExcludeReservationID \n"); 
                    query.Append("     AND ( \n");
                    query.Append("          (res.CheckInDate <= @CheckOutDate AND res.CheckOutDate >= @CheckInDate) \n");
                    query.Append("     ) \n");
                    query.Append("   ) \n");
                    query.Append("ORDER BY r.RoomNumber \n");

                    SqlParameter[] queryParams = new SqlParameter[]
                    {
                        new SqlParameter("@CheckInDate", checkIn),
                        new SqlParameter("@CheckOutDate", checkOut),
                        new SqlParameter("@ExcludeReservationID", currentReservationId)
                    };

                    var result = await dbUtil.ExecuteQueryAsync(query.ToString(), queryParams);

                    await Logs.LogInformationAsync(
                        $"Retrieved {result.Rows.Count} available rooms for {checkIn:yyyy-MM-dd} to {checkOut:yyyy-MM-dd} " +
                        $"(excluding reservation #{currentReservationId})");

                    return result;
                }
            }
        }

        public async Task SaveReservationDetails(ReservationModel reservationModel, string guestName)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();
                try
                {
                    var query = new StringBuilder();
                    if (reservationModel.ReservationId != 0) return;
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
                    query.Append("SELECT r.RoomID, r.RoomNumber, rt.RoomTypeName, rt.PricePerNight, rt.MaxOccupancy ");
                    query.Append("FROM Rooms r ");
                    query.Append("INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID ");
                    query.Append("WHERE r.Status = 'Available' ");
                    query.Append("ORDER BY r.RoomNumber ");

                    return await dbUtil.ExecuteQueryAsync(query.ToString());
                }
            }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync($"Error loading all available rooms, {ex}");
                throw;
            }
        }

        public async Task<int> EditReservationDetails(ReservationModel reservationModel)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync(); // FIX: Start transaction

                try
                {
                    // Update Reservation
                    var queryReservation = new StringBuilder();
                    queryReservation.Append("UPDATE Reservations ");
                    queryReservation.Append("SET RoomID = @RoomID, ");
                    queryReservation.Append("    CheckInDate = @CheckInDate, ");
                    queryReservation.Append("    CheckOutDate = @CheckOutDate, ");
                    queryReservation.Append("    Status = @Status "); // FIX: Added Status
                    queryReservation.Append("WHERE ReservationID = @ReservationID");

                    SqlParameter[] reservationParams = new SqlParameter[]
                    {
                new SqlParameter("@RoomID", reservationModel.RoomId),
                new SqlParameter("@CheckInDate", reservationModel.CheckInDate),
                new SqlParameter("@CheckOutDate", reservationModel.CheckOutDate),
                new SqlParameter("@Status", reservationModel.Status), // FIX: Added Status parameter
                new SqlParameter("@ReservationID", reservationModel.ReservationId)
                    };

                    int rowsAffected = await dbUtil.ExecuteNonQueryAsync(queryReservation.ToString(), reservationParams);

                    if (rowsAffected == 0)
                    {
                        dbUtil.RollbackTransaction();
                        await Logs.LogWarningAsync($"No reservation found with ID {reservationModel.ReservationId}");
                        return 0;
                    }

                    // Update Billing Amount
                    /*var queryBilling = new StringBuilder();
                    queryBilling.Append("UPDATE Billing ");
                    queryBilling.Append("SET Amount = ( ");
                    queryBilling.Append("    SELECT rt.PricePerNight * DATEDIFF(DAY, @CheckInDate, @CheckOutDate) ");
                    queryBilling.Append("    FROM Rooms r ");
                    queryBilling.Append("    INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID ");
                    queryBilling.Append("    WHERE r.RoomID = @RoomID ");
                    queryBilling.Append(") ");
                    queryBilling.Append("WHERE ReservationID = @ReservationID ");
                    queryBilling.Append("AND Description = 'Room Charges'");

                    SqlParameter[] billingParams = new SqlParameter[]
                    {
                new SqlParameter("@CheckInDate", reservationModel.CheckInDate),
                new SqlParameter("@CheckOutDate", reservationModel.CheckOutDate),
                new SqlParameter("@RoomID", reservationModel.RoomId),
                new SqlParameter("@ReservationID", reservationModel.ReservationId)
                    };

                    await dbUtil.ExecuteNonQueryAsync(queryBilling.ToString(), billingParams);*/

                    dbUtil.CommitTransaction();

                    await Logs.LogUserActivityAsync(
                        SessionManager.CurrentUser.username,
                        $"Updated reservation #{reservationModel.ReservationId}"
                    );

                    return 1;
                }
                catch (Exception ex)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync($"Error editing reservation details: {ex.Message}");
                    throw new Exception("Error editing reservation details.", ex);
                }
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
    }
}
