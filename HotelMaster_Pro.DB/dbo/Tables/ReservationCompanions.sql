CREATE TABLE [dbo].[ReservationCompanions]
(
    CompanionID INT IDENTITY(1,1) PRIMARY KEY,
    ReservationID INT FOREIGN KEY REFERENCES Reservations(ReservationID),
    FullName VARCHAR(100) NOT NULL,
    ContactNumber VARCHAR(20) NOT NULL
);