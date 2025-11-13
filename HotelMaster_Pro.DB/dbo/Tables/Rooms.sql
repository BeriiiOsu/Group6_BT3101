CREATE TABLE [dbo].[Rooms]
(
	RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber VARCHAR(10) UNIQUE NOT NULL,
    RoomTypeID INT FOREIGN KEY REFERENCES RoomTypes(RoomTypeID),
    [Status] VARCHAR(20) CHECK (Status IN ('Available', 'Occupied', 'Maintenance')) DEFAULT 'Available'
)
