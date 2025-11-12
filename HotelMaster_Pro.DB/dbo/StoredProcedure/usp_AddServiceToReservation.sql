CREATE PROCEDURE [dbo].[usp_AddServiceToReservation]
    @ReservationID INT,
    @ServiceID INT,
    @ServiceDate DATE,
    @Quantity INT
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @ServicePrice DECIMAL(10, 2);
        DECLARE @TotalPrice DECIMAL(10, 2);

        -- Get service price
        SELECT @ServicePrice = Price FROM Services WHERE ServiceID = @ServiceID;
        SET @TotalPrice = @ServicePrice * @Quantity;

        -- Add service to reservation
        INSERT INTO ReservationServices (ReservationID, ServiceID, ServiceDate, Quantity, TotalPrice)
        VALUES (@ReservationID, @ServiceID, @ServiceDate, @Quantity, @TotalPrice);

        -- Add to billing
        DECLARE @ServiceName VARCHAR(50);
        SELECT @ServiceName = ServiceName FROM Services WHERE ServiceID = @ServiceID;

        INSERT INTO Billing (ReservationID, ServiceDate, Description, Amount, BillingStatus)
        VALUES (@ReservationID, @ServiceDate, @ServiceName + ' (Qty: ' + CAST(@Quantity AS VARCHAR) +')', @TotalPrice, 'Unpaid');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END