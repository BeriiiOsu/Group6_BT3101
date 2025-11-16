using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Repository
{
    public class TransferRoomRepository
    {
        public async Task<DataTable> GetActiveReservationsForTransfer(int currentReservationId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT r.ReservationID, r.GuestID, ");
                query.Append("g.FirstName + ' ' + g.LastName AS GuestName, ");
                query.Append("rm.RoomID, rm.RoomNumber, ");
                query.Append("rt.RoomTypeName, rt.PricePerNight, ");
                query.Append("r.CheckInDate, r.CheckOutDate, ");
                query.Append("DATEDIFF(DAY, CAST(GETDATE() AS DATE), r.CheckOutDate) AS RemainingNights ");
                query.Append("FROM Reservations r ");
                query.Append("INNER JOIN Guests g ON r.GuestID = g.GuestID ");
                query.Append("INNER JOIN Rooms rm ON r.RoomID = rm.RoomID ");
                query.Append("INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID ");
                query.Append("WHERE r.ReservationID = @SearchTerm ");

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SearchTerm", currentReservationId)
                };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }

        public async Task<DataTable> GetAvailableRoomsForTransfer(DateTime checkInDate, DateTime checkOutDate, int currentRoomId)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                var query = new StringBuilder();
                query.Append("SELECT r.RoomID, r.RoomNumber, rt.RoomTypeName, rt.PricePerNight, rt.MaxOccupancy ");
                query.Append("FROM Rooms r ");
                query.Append("INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID ");
                query.Append("WHERE r.Status = 'Available' ");
                query.Append("AND r.RoomID != @CurrentRoomID ");
                query.Append("AND r.RoomID NOT IN ( ");
                query.Append("    SELECT res.RoomID ");
                query.Append("    FROM Reservations res ");
                query.Append("    WHERE res.Status IN ('Confirmed', 'CheckedIn', 'Pending') ");
                query.Append("    AND (res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @CheckInDate) ");
                query.Append(") ");
                query.Append("ORDER BY rt.PricePerNight DESC, r.RoomNumber");

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CheckInDate", checkInDate),
                    new SqlParameter("@CheckOutDate", checkOutDate),
                    new SqlParameter("@CurrentRoomID", currentRoomId)
                };

                return await dbUtil.ExecuteQueryAsync(query.ToString(), parameters);
            }
        }

        public async Task<int> ProcessRoomTransfer(RoomTransferModel transfer, bool applyDowngradeCredit)
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();
                await dbUtil.BeginTransactionAsync();

                try
                {
                    // update Reservation with new room
                    var updateReservationQuery = new StringBuilder();
                    updateReservationQuery.Append("UPDATE Reservations ");
                    updateReservationQuery.Append("SET RoomID = @NewRoomID ");
                    updateReservationQuery.Append("WHERE ReservationID = @ReservationID");

                    SqlParameter[] reservationParams = new SqlParameter[]
                    {
                        new SqlParameter("@NewRoomID", transfer.NewRoomId),
                        new SqlParameter("@ReservationID", transfer.ReservationId)
                    };

                    await dbUtil.ExecuteNonQueryAsync(updateReservationQuery.ToString(), reservationParams);

                    // update old room status to Available
                    var updateOldRoomQuery = "UPDATE Rooms SET Status = 'Available' WHERE RoomID = @OldRoomID";
                    SqlParameter[] oldRoomParams = new SqlParameter[]
                    {
                        new SqlParameter("@OldRoomID", transfer.OldRoomId)
                    };
                    await dbUtil.ExecuteNonQueryAsync(updateOldRoomQuery, oldRoomParams);

                    var auditQuery = new StringBuilder();
                    auditQuery.Append("INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus) ");
                    auditQuery.Append("VALUES (@ReservationID, @ServiceDate, @Description, 0.00, 'Paid')");

                    string auditDescription = $"Room Transfer: {transfer.OldRoomNumber} ({transfer.OldRoomType}) to {transfer.NewRoomNumber} ({transfer.NewRoomType}). Reason: {transfer.Reason}";

                    SqlParameter[] auditParams = new SqlParameter[]
                    {
                        new SqlParameter("@ReservationID", transfer.ReservationId),
                        new SqlParameter("@ServiceDate", transfer.TransferDate),
                        new SqlParameter("@Description", auditDescription)
                    };

                    await dbUtil.ExecuteNonQueryAsync(auditQuery.ToString(), auditParams);

                    // apply billing adjustments based on transfer type
                    if (transfer.TransferType == "Upgrade")
                    {
                        // charge for upgrade
                        decimal upgradeCharge = transfer.PriceDifference * transfer.RemainingNights;
                        var upgradeQuery = new StringBuilder();
                        upgradeQuery.Append("INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus) ");
                        upgradeQuery.Append("VALUES (@ReservationID, @ServiceDate, @Description, @Amount, 'Unpaid')");

                        string upgradeDescription = $"Room Upgrade Charge: (₱{transfer.NewRoomRate:N2} - ₱{transfer.OldRoomRate:N2}) × {transfer.RemainingNights} nights";

                        SqlParameter[] upgradeParams = new SqlParameter[]
                        {
                            new SqlParameter("@ReservationID", transfer.ReservationId),
                            new SqlParameter("@ServiceDate", transfer.TransferDate),
                            new SqlParameter("@Description", upgradeDescription),
                            new SqlParameter("@Amount", upgradeCharge)
                        };

                        await dbUtil.ExecuteNonQueryAsync(upgradeQuery.ToString(), upgradeParams);
                    }
                    else if (transfer.TransferType == "Downgrade" && applyDowngradeCredit)
                    {
                        // credit for downgrade
                        decimal downgradeCredit = Math.Abs(transfer.PriceDifference) * transfer.RemainingNights;
                        var downgradeQuery = new StringBuilder();
                        downgradeQuery.Append("INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus) ");
                        downgradeQuery.Append("VALUES (@ReservationID, @ServiceDate, @Description, @Amount, 'Paid')");

                        string downgradeDescription = $"Room Downgrade Credit: (₱{transfer.OldRoomRate:N2} - ₱{transfer.NewRoomRate:N2}) × {transfer.RemainingNights} nights";

                        SqlParameter[] downgradeParams = new SqlParameter[]
                        {
                            new SqlParameter("@ReservationID", transfer.ReservationId),
                            new SqlParameter("@ServiceDate", transfer.TransferDate),
                            new SqlParameter("@Description", downgradeDescription),
                            new SqlParameter("@Amount", -downgradeCredit)
                        };

                        await dbUtil.ExecuteNonQueryAsync(downgradeQuery.ToString(), downgradeParams);
                    }

                    dbUtil.CommitTransaction();

                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Room Transfer: Reservation #{transfer.ReservationId} from Room {transfer.OldRoomNumber} to {transfer.NewRoomNumber} ({transfer.TransferType})");

                    return 1; // Success
                }
                catch (Exception ex)
                {
                    dbUtil.RollbackTransaction();
                    await Logs.LogErrorAsync($"Error processing room transfer: {ex.Message}");
                    throw;
                }
            }
        }
    }
}