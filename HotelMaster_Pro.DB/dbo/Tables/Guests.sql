CREATE TABLE [dbo].[Guests]
(
	GuestID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender CHAR(10) CHECK (Gender IN ('M', 'F')) NOT NULL,
    Phone VARCHAR(15) NOT NULL UNIQUE,
    Email VARCHAR(50) NOT NULL UNIQUE,
	[Address] VARCHAR(100) NOT NULL,
	EmergencyContact VARCHAR(50)
)
