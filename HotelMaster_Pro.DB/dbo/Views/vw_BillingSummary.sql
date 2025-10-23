CREATE VIEW [dbo].[vw_BillingSummary]
	AS 
    SELECT 
        b.BillingID,
        r.ReservationID,
        g.FirstName + ' ' + g.LastName AS GuestName,
        rm.RoomNumber,
        b.ServiceDate,
        b.Description,
        b.Amount,
        b.BillingStatus,
        ISNULL(p.TotalPaid, 0) AS TotalPaid,
        b.Amount - ISNULL(p.TotalPaid, 0) AS Balance
    FROM Billing b
    INNER JOIN Reservations r ON b.ReservationID = r.ReservationID
    INNER JOIN Guests g ON r.GuestID = g.GuestID
    INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
    LEFT JOIN (
        SELECT BillingID, SUM(AmountPaid) AS TotalPaid
        FROM Payments
        GROUP BY BillingID
    ) p ON b.BillingID = p.BillingID;
