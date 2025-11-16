CREATE PROCEDURE [dbo].[usp_GetReservationDetails]
	@ReservationID INT
AS
	SELECT 
        g.FirstName + ' ' + g.LastName AS GuestName,
        rm.RoomNumber,
        r.CheckInDate,
        r.CheckOutDate,
        r.Status
     FROM Reservations r
     INNER JOIN Guests g ON r.GuestID = g.GuestID
     INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
     WHERE r.ReservationID = @ReservationID 
     ORDER BY ReservationID DESC
RETURN 0