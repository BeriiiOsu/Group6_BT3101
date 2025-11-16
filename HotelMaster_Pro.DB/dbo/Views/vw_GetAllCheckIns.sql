CREATE VIEW [dbo].[vw_GetAllCheckIns]
	AS SELECT 
    r.ReservationID,
    CONCAT(g.FirstName, ' ', g.LastName) AS GuestName,
    g.Phone,
    rm.RoomNumber,
    rt.RoomTypeName,
    r.CheckInDate,
    r.CheckOutDate, 
    DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights,
    r.Status
FROM 
    dbo.Reservations AS r 
    INNER JOIN dbo.Guests AS g ON r.GuestID = g.GuestID 
    INNER JOIN dbo.Rooms AS rm ON r.RoomID = rm.RoomID 
    INNER JOIN dbo.RoomTypes AS rt ON rm.RoomTypeID = rt.RoomTypeID
WHERE 
    r.Status = 'Confirmed' OR r.Status = 'AwaitingCheckIn'
    AND r.CheckInDate >= CAST(GETDATE() AS DATE)