CREATE PROCEDURE [dbo].[usp_GetRoomAvailability]
    @CheckInDate DATETIME,
    @CheckOutDate DATETIME
AS
BEGIN
    SELECT 
        r.RoomID,
        r.RoomNumber,
        rt.RoomTypeName,
        rt.PricePerNight,
        rt.MaxOccupancy,
		rt.NumberOfBeds,
        r.Status
    FROM Rooms r
    INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID
    WHERE r.RoomID NOT IN (
        SELECT RoomID FROM Reservations
        WHERE Status IN ('Confirmed', 'CheckedIn')
        AND (
            (@CheckInDate BETWEEN CheckInDate AND CheckOutDate) OR
            (@CheckOutDate BETWEEN CheckInDate AND CheckOutDate) OR
            (CheckInDate BETWEEN @CheckInDate AND @CheckOutDate)
        )
    )
    AND r.Status = 'Available';
END