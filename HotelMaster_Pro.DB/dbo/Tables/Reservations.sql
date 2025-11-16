CREATE TABLE [dbo].[Reservations]
(
    ReservationID INT IDENTITY(1000000,1) PRIMARY KEY,
    GuestID INT FOREIGN KEY REFERENCES Guests(GuestID),
    RoomID INT FOREIGN KEY REFERENCES Rooms(RoomID),
    CheckInDate DATETIME NOT NULL,
    CheckOutDate DATETIME NOT NULL,
    [Status] VARCHAR(20) CHECK (Status IN ('Pending', 'Confirmed', 'Cancelled', 'CheckedIn', 'CheckedOut', 'AwaitingCheckIn')) DEFAULT 'Pending',
    CreatedDate DATETIME DEFAULT GETDATE(),
    CreatedBy INT FOREIGN KEY REFERENCES Users(UserID)
)