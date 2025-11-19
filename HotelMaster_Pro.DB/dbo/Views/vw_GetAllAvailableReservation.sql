CREATE VIEW [dbo].[vw_GetAllAvailableReservation]
	AS SELECT r.ReservationID, 
          'Res #' + CAST(r.ReservationID AS VARCHAR) + ' - ' +
           g.FirstName + ' ' + g.LastName + ' - Room ' + rm.RoomNumber AS DisplayText,
		   g.Phone,
		   g.Email,
		   g.DateOfBirth,
		   r.CreatedDate,
		   r.[Status]
       FROM Reservations r
       INNER JOIN Guests g ON r.GuestID = g.GuestID
       INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
       WHERE r.Status IN('Pending','AwaitingCheckIn', 'CheckedIn', 'CheckedOut', 'Confirmed')