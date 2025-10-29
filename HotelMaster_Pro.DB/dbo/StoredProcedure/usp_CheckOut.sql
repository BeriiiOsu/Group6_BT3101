CREATE PROCEDURE [dbo].[usp_CheckOut]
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
        SET Status = 'CheckedOut' 
        WHERE ReservationID = @ReservationID AND Status = 'CheckedIn';

        -- Update room status
        UPDATE Rooms 
        SET Status = 'Available' 
        WHERE RoomID = @RoomID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END