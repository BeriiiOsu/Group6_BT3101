CREATE VIEW [dbo].[vw_GetAllReservations]
	AS 
	SELECT r.ReservationID, 
       g.GuestID,
       g.FirstName + ' ' + g.LastName AS GuestName,
       rm.RoomID,
       rm.RoomNumber,
       rt.PricePerNight AS Rate,
       rt.RoomTypeName,
       r.CheckInDate,
       r.CheckOutDate,
       r.[Status],
       DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights,
       rt.PricePerNight * DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS TotalAmount,
	   u.Username + ' (' + u.[Role] + ')' AS 'CreatedBy'
    FROM Reservations r
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID
	INNER JOIN Users u ON r.CreatedBy = u.UserID