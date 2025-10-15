CREATE TABLE [dbo].[Users]
(
	UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(255) NOT NULL,
    FullName VARCHAR(100),
    Role VARCHAR(20) CHECK (Role IN ('Admin', 'FrontDesk')),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
)
