CREATE VIEW [dbo].[vw_GetOverdueCheckouts]
	AS 
		SELECT 
			r.ReservationID, g.FirstName + ' ' + g.LastName AS GuestName, 
			rm.RoomNumber, rt.RoomTypeName, rt.PricePerNight,
			r.CheckInDate, r.CheckOutDate, 
			DATEDIFF(DAY, r.CheckOutDate, GETDATE()) AS DaysOverdue,
			rt.PricePerNight * DATEDIFF(DAY, r.CheckOutDate, GETDATE()) AS OverdueCharges 
		FROM Reservations r 
		INNER JOIN Guests g ON r.GuestID = g.GuestID 
		INNER JOIN Rooms rm ON r.RoomID = rm.RoomID 
		INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID 
		WHERE r.Status = 'CheckedIn' 
		AND CAST(r.CheckOutDate AS DATE) < CAST(GETDATE() AS DATE) 