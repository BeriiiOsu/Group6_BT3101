CREATE TABLE [dbo].[RoomTypes]
(
	RoomTypeID INT IDENTITY(1,1) PRIMARY KEY,
    RoomTypeName VARCHAR(50) NOT NULL,
    [Description] TEXT,
    PricePerNight DECIMAL(10, 2) NOT NULL,
    MaxOccupancy INT NOT NULL,
    NumberOfBeds INT NOT NULL
)
