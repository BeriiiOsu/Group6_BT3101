CREATE VIEW [dbo].[vw_GetAllRoomTypes]
	AS 
	SELECT 
		RoomTypeID, 
		RoomTypeName, 
		Description,
		PricePerNight, MaxOccupancy
	FROM RoomTypes 