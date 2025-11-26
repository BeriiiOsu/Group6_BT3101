CREATE TABLE [dbo].[Services]
(
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName VARCHAR(50) NOT NULL,
    ServiceCategory VARCHAR(50) NOT NULL,
    [Description] TEXT,
    Price DECIMAL(10, 2) NOT NULL,
    ServiceStatus VARCHAR(20) CHECK (ServiceStatus IN ('Available', 'Unavailable')) DEFAULT 'Available'
)
