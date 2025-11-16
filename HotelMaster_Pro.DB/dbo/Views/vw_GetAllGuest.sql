CREATE VIEW [dbo].[vw_GetAllGuest]
	AS SELECT 
        GuestID, 
        FirstName, 
        LastName, 
        DateOfBirth, 
        Gender,
        Address, 
        Email, 
        EmergencyContact, 
        Phone 
       FROM Guests
