CREATE VIEW [dbo].[vw_LoadRecentReservations]
	AS 
    SELECT TOP 10
         r.ReservationID,
         g.FirstName + ' ' + g.LastName AS GuestName,
         rm.RoomNumber,
         rt.RoomTypeName,
         r.CheckInDate,
         r.CheckOutDate,
         r.Status,
         DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights
    FROM Reservations r
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID;