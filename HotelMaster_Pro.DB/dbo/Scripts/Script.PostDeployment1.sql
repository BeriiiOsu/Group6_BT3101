/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES
('pK9h2XUr+RYAMvwlnfNTpQ==', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('zQLrRMTbaT4gjGEkHYaPrA==', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('pYZd90y1FVid5Mf80ocnUg==', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('HpVN6DoVEiU2bxSRBYfQIw==', '24apQePBGsENIQ3QUcpbJQ==', 'Gary Aguilar', 'FrontDesk', 1),
('Ue8I5/92aevGxAeuhInZnEccBhOiIegzJIUFAFfQko8=', '24apQePBGsENIQ3QUcpbJQ==', 'John Patrick Admana', 'FrontDesk', 1),
('1soUygs+r+jpYpRX1x9JxA==', '24apQePBGsENIQ3QUcpbJQ==', 'Christine Sandoval', 'FrontDesk', 1);

INSERT INTO [dbo].[Guests] (FirstName, LastName, DateOfBirth, Gender, Phone, Email, [Address], EmergencyContact)
VALUES
('Maria', 'Santos', '1990-05-15', 'F', '09171234567', 'maria.santos@gmail.com', 'Manila, Metro Manila', 'Jose Santos'),
('Juan', 'Dela Cruz', '1985-08-22', 'M', '09182345678', 'juan.delacruz@yahoo.com', 'Quezon City, Metro Manila', 'Maria Dela Cruz'),
('Anna', 'Garcia', '1992-02-10', 'F', '09203456789', 'anna.garcia@outlook.com', 'Makati, Metro Manila', NULL),
('Jose', 'Reyes', '1988-11-30', 'M', '09154567890', 'jose.reyes@gmail.com', 'Imus, Cavite', 'Lita Reyes'),
('Lita', 'Mercado', '1995-07-19', 'F', '09225678901', 'lita.mercado@yahoo.com', 'Pasig, Metro Manila', 'Ramon Mercado'),
('Ramon', 'Gonzales', '1980-01-05', 'M', '09176789012', 'ramon.gonzales@hotmail.com', 'Davao City, Davao del Sur', NULL),
('Elena', 'Torres', '1998-03-25', 'F', '09187890123', 'elena.torres@gmail.com', 'Manila, Metro Manila', 'Miguel Torres'),
('Miguel', 'Lim', '1975-09-12', 'M', '09208901234', 'miguel.lim@yahoo.com', 'Makati, Metro Manila', 'Susan Lim'),
('Susan', 'Sy', '1978-12-01', 'F', '09159012345', 'susan.sy@outlook.com', 'Pasig, Metro Manila', NULL),
('Pedro', 'Villanueva', '2000-06-08', 'M', '09220123456', 'pedro.villanueva@gmail.com', 'Mandaluyong, Metro Manila', 'Maria Villanueva'),
('Carla', 'Fernandez', '1993-04-14', 'F', '09171122334', 'carla.fernandez@hotmail.com', 'Manila, Metro Manila', 'Carlos Fernandez'),
('Carlos', 'Yap', '1991-10-20', 'M', '09182233445', 'carlos.yap@gmail.com', 'Pasay, Metro Manila', NULL),
('Sofia', 'Mendoza', '1982-07-29', 'F', '09203344556', 'sofia.mendoza@yahoo.com', 'Baguio, Benguet', 'Luis Mendoza'),
('Luis', 'Aquino', '1983-03-03', 'M', '09154455667', 'luis.aquino@outlook.com', 'Bacolod, Negros Occidental', 'Teresa Aquino'),
('Teresa', 'Ocampo', '1999-12-18', 'F', '09225566778', 'teresa.ocampo@gmail.com', 'Naga, Camarines Sur', 'Roberto Ocampo'),
('Roberto', 'Diaz', '1979-02-28', 'M', '09176677889', 'roberto.diaz@yahoo.com', 'Cebu City, Cebu', NULL),
('Isabel', 'Cruz', '1994-08-07', 'F', '09187788990', 'isabel.cruz@gmail.com', 'Cebu City, Cebu', 'Juan Cruz'),
('Antonio', 'Bautista', '1986-05-21', 'M', '09208899001', 'antonio.bautista@hotmail.com', 'Manila, Metro Manila', 'Clara Bautista'),
('Clara', 'Salazar', '1987-11-11', 'F', '09159900112', 'clara.salazar@yahoo.com', 'Cebu City, Cebu', NULL),
('Enrique', 'Go', '1996-01-31', 'M', '09221011223', 'enrique.go@gmail.com', 'Davao City, Davao del Sur', 'Felicia Go'),
('Felicia', 'Tan', '1997-09-09', 'F', '09172122334', 'felicia.tan@outlook.com', 'Davao City, Davao del Sur', NULL),
('Gabriel', 'Lopez', '1984-06-25', 'M', '09183233445', 'gabriel.lopez@gmail.com', 'Pasay, Metro Manila', 'Hannah Lopez'),
('Hannah', 'Pascual', '1989-04-02', 'F', '09204344556', 'hannah.pascual@yahoo.com', 'Quezon City, Metro Manila', 'Gabriel Pascual'),
('Ivan', 'Ramirez', '1990-10-17', 'M', '09155455667', 'ivan.ramirez@hotmail.com', 'Quezon City, Metro Manila', 'Jasmine Ramirez'),
('Jasmine', 'De Leon', '1991-03-12', 'F', '09226566778', 'jasmine.deleon@gmail.com', 'Quezon City, Metro Manila', NULL),
('Kevin', 'Sarmiento', '1976-12-28', 'M', '09177677889', 'kevin.sarmiento@outlook.com', 'Quezon City, Metro Manila', 'Linda Sarmiento'),
('Linda', 'Chua', '1977-08-16', 'F', '09188788990', 'linda.chua@gmail.com', 'Quezon City, Metro Manila', 'Kevin Sarmiento'),
('Michael', 'Perez', '1981-05-04', 'M', '09209899001', 'michael.perez@yahoo.com', 'Quezon City, Metro Manila', 'Nora Perez'),
('Nora', 'Marcos', '1983-02-19', 'F', '09151011223', 'nora.marcos@gmail.com', 'Quezon City, Metro Manila', NULL),
('Oscar', 'Valdez', '1995-11-05', 'M', '09222122334', 'oscar.valdez@hotmail.com', 'Quezon City, Metro Manila', 'Pamela Valdez'),
('Pamela', 'Jimenez', '1996-07-23', 'F', '09173233445', 'pamela.jimenez@gmail.com', 'Quezon City, Metro Manila', 'Oscar Valdez'),
('Quintin', 'Agbayani', '1974-01-01', 'M', '09184344556', 'quintin.agbayani@yahoo.com', 'Quezon City, Metro Manila', 'Rita Agbayani'),
('Rita', 'Alonzo', '1975-06-11', 'F', '09205455667', 'rita.alonzo@outlook.com', 'Quezon City, Metro Manila', NULL),
('Steven', 'Cabrera', '1988-09-27', 'M', '09156566778', 'steven.cabrera@gmail.com', 'Quezon City, Metro Manila', 'Tina Cabrera'),
('Tina', 'David', '1990-03-07', 'F', '09227677889', 'tina.david@hotmail.com', 'Quezon City, Metro Manila', 'Steven Cabrera'),
('Victor', 'Estrella', '1992-10-30', 'M', '09178788990', 'victor.estrella@yahoo.com', 'Quezon City, Metro Manila', 'Wendy Estrella'),
('Wendy', 'Fajardo', '1993-12-14', 'F', '09189899001', 'wendy.fajardo@gmail.com', 'Quezon City, Metro Manila', NULL),
('Xavier', 'Guerrero', '1985-02-02', 'M', '09201011223', 'xavier.guerrero@outlook.com', 'Quezon City, Metro Manila', 'Yara Guerrero'),
('Yara', 'Ignacio', '1986-11-17', 'F', '09152122334', 'yara.ignacio@gmail.com', 'Quezon City, Metro Manila', 'Xavier Guerrero'),
('Zoren', 'Laxa', '1997-04-26', 'M', '09223233445', 'zoren.laxa@yahoo.com', 'Quezon City, Metro Manila', NULL),
('Alice', 'Manalo', '1999-01-10', 'F', '09174344556', 'alice.manalo@gmail.com', 'Quezon City, Metro Manila', 'Ben Manalo'),
('Ben', 'Nolasco', '1998-08-08', 'M', '09185455667', 'ben.nolasco@hotmail.com', 'Quezon City, Metro Manila', 'Alice Manalo'),
('Cynthia', 'Ortiz', '1980-07-07', 'F', '09206566778', 'cynthia.ortiz@gmail.com', 'Quezon City, Metro Manila', 'David Ortiz'),
('David', 'Quizon', '1979-05-05', 'M', '09157677889', 'david.quizon@yahoo.com', 'Quezon City, Metro Manila', NULL),
('Erica', 'Ramos', '1994-10-10', 'F', '09228788990', 'erica.ramos@outlook.com', 'Quezon City, Metro Manila', 'Fred Ramos'),
('Fred', 'Solomon', '1993-11-23', 'M', '09179899001', 'fred.solomon@gmail.com', 'Quezon City, Metro Manila', 'Erica Ramos'),
('Gina', 'Tolentino', '1987-06-18', 'F', '09181011223', 'gina.tolentino@yahoo.com', 'Quezon City, Metro Manila', NULL),
('Hector', 'Umali', '1984-09-01', 'M', '09202122334', 'hector.umali@gmail.com', 'Quezon City, Metro Manila', 'Irene Umali'),
('Irene', 'Vicente', '1985-04-16', 'F', '09153233445', 'irene.vicente@hotmail.com', 'Quezon City, Metro Manila', 'Hector Umali'),
('Ricardo', 'Jimenez', '1985-04-12', 'M', '09173012345', 'ricardo.j@gmail.com', 'Quezon City, Metro Manila', 'Maria Jimenez');



INSERT INTO RoomTypes (RoomTypeName, Description, PricePerNight, MaxOccupancy, NumberOfBeds) VALUES
('Single', 'Single bed room with basic amenities', 4350.00, 1, 1),
('Studio', 'Compact room with kitchenette and workspace', 5510.00, 1, 1),
('Twin', 'Two single beds, perfect for friends', 6380.00, 2, 2),
('Double', 'Double bed room with city view', 6960.00, 2, 1),
('Deluxe', 'Premium room with ocean view and balcony', 10440.00, 3, 2),
('Family', 'Large room with multiple beds for families', 11600.00, 5, 3),
('Suite', 'Luxury suite with living area and kitchenette', 14500.00, 4, 2),
('Honeymoon Suite', 'Romantic suite with king bed and spa bath', 16240.00, 2, 1);


INSERT INTO Rooms (RoomNumber, RoomTypeID, Status) VALUES
('101', 1, 'Available'),
('102', 1, 'Available'),
('103', 2, 'Available'),
('104', 2, 'Available'),
('105', 3, 'Available'),
('201', 1, 'Available'),
('202', 2, 'Available'),
('203', 2, 'Available'),
('204', 3, 'Available'),
('205', 4, 'Available'),
('301', 2, 'Available'),
('302', 3, 'Available'),
('303', 4, 'Available'),
('304', 5, 'Available'),
('305', 6, 'Available'),
('401', 1, 'Available'),
('402', 2, 'Available'),
('403', 3, 'Available'),
('404', 4, 'Available'),
('405', 5, 'Available'),
('501', 4, 'Available'),
('502', 5, 'Available'),
('503', 6, 'Available'),
('504', 6, 'Available'),
('505', 5, 'Available'),
('601', 4, 'Available'),
('602', 5, 'Available'),
('603', 6, 'Available'),
('604', 5, 'Available'),
('605', 6, 'Available');

INSERT INTO Services (ServiceName, Description, Price, ServiceCategory) VALUES
-- DINING & F&B (Food & Beverage)
('Breakfast Buffet', 'Daily international breakfast buffet per person', 850.00, 'Dining'),
('Filipino Breakfast', 'Tapsilog, Longsilog, or Tocilog with coffee', 450.00, 'Dining'),
('Club Sandwich', 'Triple-decker sandwich with fries', 550.00, 'Room Service'),
('Crispy Pata Platter', 'Deep-fried pork knuckles (Good for 2-3)', 1250.00, 'Room Service'),
('Halo-Halo Special', 'Traditional shaved ice dessert with ube ice cream', 350.00, 'Room Service'),
('San Miguel Bucket', 'Bucket of 6 local beers', 750.00, 'Mini Bar'),
('Bottled Water (L)', '1 Liter premium mineral water', 120.00, 'Mini Bar'),
('Mini Bar - Soda', 'Canned soda (Coke/Sprite/Royal)', 150.00, 'Mini Bar'),
('Mini Bar - Chips', 'Imported potato chips', 200.00, 'Mini Bar'),

-- WELLNESS & RECREATION
('Hilot Massage', 'Traditional Filipino massage (60 mins)', 1800.00, 'Spa/Wellness'),
('Swedish Massage', 'Relaxing oil massage (60 mins)', 1500.00, 'Spa/Wellness'),
('Deep Tissue Massage', 'Therapeutic muscle relief (90 mins)', 2500.00, 'Spa/Wellness'),
('Gym Day Pass', 'Access to fitness center for non-registered guests', 500.00, 'Recreation'),
('Pool Cabana Rental', 'Private cabana rental with towel service (4 hours)', 1200.00, 'Recreation'),

-- HOUSEKEEPING & AMENITIES
('Extra Bed', 'Roll-away bed with linens per night', 1500.00, 'Housekeeping'),
('Laundry - Wash & Fold', 'Regular laundry service (per kg)', 250.00, 'Laundry'),
('Dry Cleaning - Suit', 'Professional dry cleaning for suit/barong', 800.00, 'Laundry'),
('Pressing Service', 'Ironing service per item', 150.00, 'Laundry'),
('Lost Key Card Fee', 'Replacement for lost or damaged key card', 500.00, 'Miscellaneous'),
('Late Check-out', 'Extension of stay until 6:00 PM', 2000.00, 'Miscellaneous'),

-- TRANSPORT & BUSINESS
('Airport Transfer (Sedan)', 'Pick-up/Drop-off NAIA Terminals (Max 3 pax)', 2500.00, 'Transportation'),
('Airport Transfer (Van)', 'Pick-up/Drop-off NAIA Terminals (Max 8 pax)', 4500.00, 'Transportation'),
('Car Rental with Driver', 'City usage per 8 hours', 6000.00, 'Transportation'),
('Valet Parking', 'Overnight valet parking fee', 300.00, 'Parking'),
('Conference Room A', 'Function room rental per hour', 3500.00, 'Business Center'),
('Printing Service', 'Document printing (Color, per page)', 25.00, 'Business Center');

--INSERT INTO Reservations (GuestID, RoomID, CheckInDate, CheckOutDate, Status, CreatedBy) VALUES
--(1, 1, '2025-11-10', '2025-11-13', 'Confirmed', 2),
--(2, 5, '2025-11-12', '2025-11-16', 'Confirmed', 2),
--(3, 10, '2025-11-05', '2025-11-07', 'CheckedIn', 3),
--(4, 15, '2025-10-28', '2025-10-31', 'CheckedOut', 2),
--(5, 20, '2025-11-15', '2025-11-18', 'Pending', 3);