CREATE VIEW [dbo].[vw_AvailableRooms]
	AS 
        SELECT 
            r.RoomID,
            r.RoomNumber,
            rt.RoomTypeName,
            rt.Description,
            rt.PricePerNight,
            rt.MaxOccupancy,
            r.Status
        FROM Rooms r
            INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID
        WHERE r.Status = 'Available';