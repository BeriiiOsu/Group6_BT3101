CREATE PROCEDURE [dbo].[usp_GetActiveReservationsForTransfer]
	@SearchTerm INT
AS
	SELECT r.ReservationID, r.GuestID, 
	g.FirstName + ' ' + g.LastName AS GuestName, 
	rm.RoomID, rm.RoomNumber, 
	rt.RoomTypeName, rt.PricePerNight, 
	r.CheckInDate, r.CheckOutDate, 
	DATEDIFF(DAY, CAST(GETDATE() AS DATE), r.CheckOutDate) AS RemainingNights 
	FROM Reservations r 
	INNER JOIN Guests g ON r.GuestID = g.GuestID 
	INNER JOIN Rooms rm ON r.RoomID = rm.RoomID 
	INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID 
	WHERE r.ReservationID = @SearchTerm 
RETURN 0