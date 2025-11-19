CREATE PROCEDURE [dbo].[usp_ApplyDailyOverdueCharges]
AS
BEGIN
	SET NOCOUNT ON;
INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus)
    SELECT
        r.ReservationID,
        GETDATE() AS BillingDate,
        'Overdue Charge' AS Description,
        rt.PricePerNight AS Amount,
        'Unpaid' AS BillingStatus
    FROM Reservations r
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID
    WHERE
        r.Status = 'CheckedIn'
        AND CAST(r.CheckOutDate AS DATE) < CAST(GETDATE() AS DATE)
		AND NOT EXISTS (
            SELECT 1
            FROM Billing b
            WHERE
                b.ReservationID = r.ReservationID
                AND CAST(b.Description AS NVARCHAR(MAX)) = N'Overdue Charge'
                AND CAST(b.ServiceDate AS DATE) = CAST(GETDATE() AS DATE)
        );
END