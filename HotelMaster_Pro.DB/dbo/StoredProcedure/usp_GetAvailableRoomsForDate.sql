CREATE PROCEDURE [dbo].[usp_GetAvailableRoomsForDate]
	@SelectedDate DATETIME
AS
	SELECT 
        r.RoomID,
        r.RoomNumber,
        rt.RoomTypeName,
        rt.Description,
        rt.PricePerNight,
        rt.MaxOccupancy,
        rt.NumberOfBeds,
        r.Status
    FROM Rooms r
    INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID
    WHERE (r.Status = 'Available' OR  r.Status = 'Maintenance')
    AND r.RoomID NOT IN (
        SELECT RoomID 
        FROM Reservations
        WHERE Status IN ('Confirmed', 'CheckedIn')
        AND @SelectedDate >= CAST(CheckInDate AS DATE)
        AND @SelectedDate <= CAST(CheckOutDate AS DATE)
    )
        ORDER BY r.RoomNumber
RETURN 0