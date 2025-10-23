CREATE VIEW [dbo].[vw_GuestReservationDetails]
	AS 
    SELECT 
        r.ReservationID,
        g.GuestID,
        g.FirstName + ' ' + g.LastName AS GuestName,
        g.Phone,
        g.Email,
        rm.RoomNumber,
        rt.RoomTypeName,
        r.CheckInDate,
        r.CheckOutDate,
        r.Status AS ReservationStatus,
        DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS NumberOfNights,
        rt.PricePerNight * DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS TotalRoomCharges
    FROM Reservations r
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID;