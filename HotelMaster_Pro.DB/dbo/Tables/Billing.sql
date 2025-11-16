CREATE TABLE [dbo].[Billing]
(
	BillingID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT FOREIGN KEY REFERENCES Reservations(ReservationID),
    ServiceDate DATETIME NOT NULL,
    [Description] NTEXT,
    Amount DECIMAL(10, 2) NOT NULL,
    BillingStatus VARCHAR(10) CHECK (BillingStatus IN ('Unpaid', 'Paid')) DEFAULT 'Unpaid'
)
