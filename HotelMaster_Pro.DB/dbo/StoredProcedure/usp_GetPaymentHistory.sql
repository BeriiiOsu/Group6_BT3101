CREATE PROCEDURE [dbo].[usp_GetPaymentHistory]
	@ReservationID INT
AS
	SELECT 
        p.PaymentID,
        p.PaymentDate,
        b.Description AS BillingItem,
        p.AmountPaid,
        p.PaymentMethod,
        p.ReferenceNumber
    FROM Payments p
    INNER JOIN Billing b ON p.BillingID = b.BillingID
    WHERE b.ReservationID = @ReservationID
    ORDER BY p.PaymentDate DESC
RETURN 0
