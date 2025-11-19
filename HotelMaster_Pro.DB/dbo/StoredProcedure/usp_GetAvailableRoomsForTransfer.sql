CREATE PROCEDURE [dbo].[usp_GetAvailableRoomsForTransfer]
	@CurrentRoomID INT,
	@CheckInDate DATETIME,
	@CheckOutDate DATETIME
AS
	SELECT r.RoomID, r.RoomNumber, rt.RoomTypeName, rt.PricePerNight, rt.MaxOccupancy 
	FROM Rooms r 
	INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID 
	WHERE r.Status = 'Available' 
	AND r.RoomID != @CurrentRoomID 
	AND r.RoomID NOT IN ( 
	    SELECT res.RoomID 
	    FROM Reservations res 
	    WHERE res.Status IN ('Confirmed', 'CheckedIn', 'Pending') 
	    AND (res.CheckInDate < @CheckOutDate AND res.CheckOutDate > @CheckInDate) 
	) 
	ORDER BY rt.PricePerNight DESC, r.RoomNumber
RETURN 0