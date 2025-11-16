CREATE PROCEDURE [dbo].[usp_GetAvailableRooms]
	@CheckOutDate DATETIME,
	@CheckInDate DATETIME,
	@ExcludeReservationID INT
AS
	SELECT 
		r.RoomID, r.RoomNumber, rt.RoomTypeName, rt.PricePerNight, rt.MaxOccupancy 
		FROM Rooms r
	INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID 
	WHERE r.Status = 'Available' 
	AND r.RoomID NOT IN ( 
	     SELECT res.RoomID  
	     FROM Reservations res 
	     WHERE res.Status IN ('Confirmed', 'Checked-In', 'Pending') 
	     AND res.ReservationID != @ExcludeReservationID 
	     AND ( 
	          (res.CheckInDate <= @CheckOutDate AND res.CheckOutDate >= @CheckInDate) 
	     ) 
	   )
	ORDER BY r.RoomNumber
RETURN 0