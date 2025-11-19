CREATE PROCEDURE [dbo].[usp_GetBillingItems]
	@ReservationID INT
AS
	SELECT 
        BillingID,
        ServiceDate,
        Description,
        Amount,
        BillingStatus
    FROM Billing
    WHERE ReservationID = @ReservationID
    ORDER BY ServiceDate, BillingID
RETURN 0
