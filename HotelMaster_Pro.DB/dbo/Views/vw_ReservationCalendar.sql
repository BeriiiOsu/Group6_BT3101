CREATE VIEW [dbo].[vw_ReservationCalendar]
	AS 
	SELECT r.ReservationID,
           r.CheckInDate,
           r.CheckOutDate,
           r.Status,
           rm.RoomNumber,
           g.FirstName + ' ' + g.LastName AS GuestName
    FROM Reservations r
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    WHERE r.Status IN ('Confirmed', 'CheckedIn', 'Checked-In', 'Pending')
