CREATE VIEW [dbo].[vw_GetAllCheckOuts]
	AS SELECT 
   r.ReservationID,
   g.FirstName + ' ' + g.LastName AS GuestName,
   g.Phone,
   rm.RoomNumber,
   rt.RoomTypeName,
   r.CheckInDate,
   r.CheckOutDate,
   DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate) AS Nights,
   (SELECT ISNULL(SUM(Amount), 0) FROM Billing WHERE ReservationID = r.ReservationID) AS TotalBill,
   (SELECT ISNULL(SUM(AmountPaid), 0) FROM Payments p 
    INNER JOIN Billing b ON p.BillingID = b.BillingID 
    WHERE b.ReservationID = r.ReservationID) AS TotalPaid,
   r.Status
FROM Reservations r
INNER JOIN Guests g ON r.GuestID = g.GuestID
INNER JOIN Rooms rm ON r.RoomID = rm.RoomID
INNER JOIN RoomTypes rt ON rm.RoomTypeID = rt.RoomTypeID
WHERE r.Status = 'CheckedIn'