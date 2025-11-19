CREATE PROCEDURE [dbo].[usp_LoadOccupiedRoomsForDate]
	@SelectedDate DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	-- get all occupied rooms for the specified date with required columns
	SELECT 
		res.ReservationID,
		r.RoomNumber,
		rt.RoomTypeName,
		g.FirstName + ' ' + g.LastName AS GuestName,
		res.Status,
		res.CheckInDate,
		res.CheckOutDate,
		DATEDIFF(DAY, res.CheckInDate, res.CheckOutDate) AS Nights
	FROM 
		Reservations res
		INNER JOIN Rooms r ON res.RoomID = r.RoomID
		INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID
		INNER JOIN Guests g ON res.GuestID = g.GuestID
	WHERE 
		-- room is occupied on the selected date
		@SelectedDate >= CAST(res.CheckInDate AS DATE)
		AND @SelectedDate <= CAST(res.CheckOutDate AS DATE)
		AND res.Status IN ('Confirmed', 'CheckedIn', 'Pending')
	ORDER BY 
		r.RoomNumber;

	RETURN 0; 
END
