CREATE PROCEDURE [dbo].[usp_CheckIn]
    @ReservationID INT
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @RoomID INT;

        -- Get room ID
        SELECT @RoomID = RoomID FROM Reservations WHERE ReservationID = @ReservationID;

        -- Update reservation status
        UPDATE Reservations 
        SET Status = 'CheckedIn' 
        WHERE ReservationID = @ReservationID AND Status = 'Confirmed';

        -- Update room status
        UPDATE Rooms 
        SET Status = 'Occupied' 
        WHERE RoomID = @RoomID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END