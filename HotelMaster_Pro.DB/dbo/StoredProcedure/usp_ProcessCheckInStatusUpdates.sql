CREATE PROCEDURE [dbo].[usp_ProcessCheckInStatusUpdates]
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ProcessedCount INT = 0;
    DECLARE @CancelledCount INT = 0;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- update Confirmed/Pending reservations to AwaitingCheckIn when check-in date arrives
        UPDATE Reservations
        SET [Status] = 'AwaitingCheckIn'
        WHERE [Status] IN ('Confirmed', 'Pending')
        AND CAST(CheckInDate AS DATE) <= CAST(GETDATE() AS DATE)
        AND CAST(CheckInDate AS DATE) > CAST(DATEADD(DAY, -1, GETDATE()) AS DATE);
        
        SET @ProcessedCount = @@ROWCOUNT;
        
        -- auto-cancel reservations where check-in date has passed (24 hours grace period)
        UPDATE Reservations
        SET [Status] = 'Cancelled'
        WHERE [Status] IN ('AwaitingCheckIn', 'Confirmed', 'Pending')
        AND CAST(CheckInDate AS DATE) < CAST(GETDATE() AS DATE)
        AND DATEDIFF(HOUR, CheckInDate, GETDATE()) >= 24;
        
        SET @CancelledCount = @@ROWCOUNT;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END