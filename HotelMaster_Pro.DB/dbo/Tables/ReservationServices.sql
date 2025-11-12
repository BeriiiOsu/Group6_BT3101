CREATE TABLE [dbo].[ReservationServices]
(
	ReservationServiceID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT FOREIGN KEY REFERENCES Reservations(ReservationID),
    ServiceID INT FOREIGN KEY REFERENCES Services(ServiceID),
    ServiceDate DATETIME NOT NULL,
    Quantity INT DEFAULT 1,
    TotalPrice DECIMAL(10, 2)
)
