CREATE PROCEDURE [dbo].[usp_ProcessPayment]
    @BillingID INT,
    @AmountPaid DECIMAL(10, 2),
    @PaymentMethod VARCHAR(20),
    @ReferenceNumber VARCHAR(50) = NULL
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Insert payment record
        INSERT INTO Payments (BillingID, PaymentDate, AmountPaid, PaymentMethod, ReferenceNumber)
        VALUES (@BillingID, GETDATE(), @AmountPaid, @PaymentMethod, @ReferenceNumber);

        -- Check if billing is fully paid
        DECLARE @TotalAmount DECIMAL(10, 2);
        DECLARE @TotalPaid DECIMAL(10, 2);

        SELECT @TotalAmount = Amount FROM Billing WHERE BillingID = @BillingID;
        SELECT @TotalPaid = SUM(AmountPaid) FROM Payments WHERE BillingID = @BillingID;

        IF @TotalPaid >= @TotalAmount
        BEGIN
            UPDATE Billing SET BillingStatus = 'Paid' WHERE BillingID = @BillingID;

			DECLARE @Status VARCHAR(20);
			DECLARE @ReservationID INT;
			DECLARE @Description NVARCHAR(MAX);

			SELECT @Description = Description FROM Billing WHERE BillingID = @BillingID;
			SELECT @ReservationID = ReservationID FROM Billing WHERE BillingID = @BillingID;
			SELECT @Status = Status FROM Reservations WHERE ReservationID = @ReservationID;
			IF @Status = 'Pending' AND @Description = 'Room Charges'
			BEGIN
				UPDATE Reservations SET Status = 'Confirmed' WHERE ReservationID = @ReservationID;
			END

        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END