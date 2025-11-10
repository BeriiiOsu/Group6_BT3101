CREATE PROCEDURE [dbo].[usp_CreateReservation]
    @GuestID INT,
    @RoomID INT,
    @CheckInDate DATETIME,
    @CheckOutDate DATETIME,
    @CreatedBy INT,
    @ReservationID INT OUTPUT
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Check if room is available
        IF EXISTS (
            SELECT 1 FROM Reservations 
            WHERE RoomID = @RoomID 
            AND Status IN ('Confirmed', 'CheckedIn')
            AND (
                (@CheckInDate BETWEEN CheckInDate AND CheckOutDate) OR
                (@CheckOutDate BETWEEN CheckInDate AND CheckOutDate) OR
                (CheckInDate BETWEEN @CheckInDate AND @CheckOutDate)
            )
        )
        BEGIN
            RAISERROR('Room is not available for the selected dates', 16, 1);
            RETURN;
        END

        -- Create reservation
        INSERT INTO Reservations (GuestID, RoomID, CheckInDate, CheckOutDate, Status, CreatedBy)
        VALUES (@GuestID, @RoomID, @CheckInDate, @CheckOutDate, 'Pending', @CreatedBy);

        SET @ReservationID = SCOPE_IDENTITY();

        -- Create initial billing record for room charges
        DECLARE @RoomRate DECIMAL(10, 2);
        DECLARE @NumberOfNights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);

        SELECT @RoomRate = rt.PricePerNight
        FROM Rooms r
        INNER JOIN RoomTypes rt ON r.RoomTypeID = rt.RoomTypeID
        WHERE r.RoomID = @RoomID;

        INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus)
        VALUES (@ReservationID, @CheckInDate, 'Room Charges', @RoomRate * @NumberOfNights, 'Unpaid');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END