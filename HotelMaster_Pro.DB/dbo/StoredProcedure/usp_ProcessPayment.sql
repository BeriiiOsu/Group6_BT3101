CREATE PROCEDURE [dbo].[usp_ProcessPayment]
    @BillingID INT,
    @AmountPaid DECIMAL(10, 2),
    @PaymentMethod VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Insert payment record
        INSERT INTO Payments (BillingID, PaymentDate, AmountPaid, PaymentMethod)
        VALUES (@BillingID, GETDATE(), @AmountPaid, @PaymentMethod);

        -- Check if billing is fully paid
        DECLARE @TotalAmount DECIMAL(10, 2);
        DECLARE @TotalPaid DECIMAL(10, 2);

        SELECT @TotalAmount = Amount FROM Billing WHERE BillingID = @BillingID;
        SELECT @TotalPaid = SUM(AmountPaid) FROM Payments WHERE BillingID = @BillingID;

        IF @TotalPaid >= @TotalAmount
        BEGIN
            UPDATE Billing SET BillingStatus = 'Paid' WHERE BillingID = @BillingID;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END