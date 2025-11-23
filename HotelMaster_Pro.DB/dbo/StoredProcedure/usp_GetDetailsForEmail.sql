CREATE PROCEDURE [dbo].[usp_GetDetailsForEmail]
	 @BillingID int
AS
	SELECT 
		g.Email,
		r.ReservationID,
		g.LastName + ' ' + g.FirstName AS 'GuestName',
		r.CheckInDate,
		r.CheckOutDate,
		rt.RoomTypeName,
		b.Amount
	FROM Billing b
	INNER JOIN Reservations r ON r.ReservationID = b.ReservationID
	INNER JOIN Guests g ON g.GuestID = r.GuestID
	INNER JOIN Rooms rm ON rm.RoomID = r.RoomID
	INNER JOIN RoomTypes rt ON rt.RoomTypeID = rm.RoomTypeID
	WHERE CAST(b.[Description] AS NVARCHAR(MAX)) = 'Room Charges' 
	AND BillingID = @BillingID
RETURN 0
