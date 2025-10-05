CREATE TABLE [dbo].[Guests]
(
	GuestID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
	MiddleName VARCHAR(50),
    LastName VARCHAR(50) NOT NULL,
    DateOfBirth DATE,
    Sex CHAR(10) CHECK (Sex IN ('Male', 'Female')),
	[Address] VARCHAR(100),
    Email VARCHAR(50),
	PhoneCode VARCHAR(50),
    Phone VARCHAR(50)
)
