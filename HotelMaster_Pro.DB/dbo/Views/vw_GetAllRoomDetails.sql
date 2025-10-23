CREATE VIEW [dbo].[vw_GetAllRoomDetails]
	AS 
    SELECT 
        r.RoomID, 
        r.RoomNumber,
        rt.RoomTypeName,
        rt.PricePerNight, 
        rt.MaxOccupancy, 
        r.Status
     FROM Rooms r
        INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID;
