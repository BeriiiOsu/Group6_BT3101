CREATE TABLE [dbo].[Payments]
(
	PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BillingID INT FOREIGN KEY REFERENCES Billing(BillingID),
    PaymentDate DATETIME NOT NULL,
    AmountPaid DECIMAL(10, 2) NOT NULL,
    PaymentMethod VARCHAR(20) CHECK (PaymentMethod IN ('Credit Card', 'Cash', 'Bank Transfer')),
    ReferenceNumber VARCHAR(50) NULL 
)
