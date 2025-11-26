CREATE PROCEDURE [dbo].[usp_ProcessMultiplePayments]
	@bid INT,
	@amt DECIMAL(10,2),
	@date DATETIME,
	@method VARCHAR(20),
	@ref VARCHAR(50) = NULL
AS
BEGIN
	--insert payment history
	INSERT INTO Payments (
		BillingID, 
		AmountPaid, 
		PaymentDate, 
		PaymentMethod,
		ReferenceNumber
    ) 
    VALUES (@bid, @amt, @date, @method, @ref);

	--update billingstatus in billing
	UPDATE Billing SET BillingStatus = 'Paid' WHERE BillingID = @bid;

	DECLARE @Status VARCHAR(20);
	DECLARE @ReservationID INT;
	DECLARE @Description NVARCHAR(MAX);
	
	SELECT @Description = Description FROM Billing WHERE BillingID = @bid;
	SELECT @ReservationID = ReservationID FROM Billing WHERE BillingID = @bid;
	SELECT @Status = Status FROM Reservations WHERE ReservationID = @ReservationID;
	IF @Status = 'Pending' AND @Description = 'Room Charges'
	BEGIN
		UPDATE Reservations SET Status = 'Confirmed' WHERE ReservationID = @ReservationID;
	END
END
RETURN 0;