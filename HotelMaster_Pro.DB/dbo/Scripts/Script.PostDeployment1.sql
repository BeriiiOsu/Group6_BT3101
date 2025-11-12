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
('GaryAdmin', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('PatrickAdmin', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('ChrisAdmin', 'lxexlsZBhD2qh8//mHb2hg==', 'System Administrator', 'Admin', 1),
('Garyfrontdesk', '24apQePBGsENIQ3QUcpbJQ==', 'Gary Aguilar', 'FrontDesk', 1),
('Patrickfrontdesk', '24apQePBGsENIQ3QUcpbJQ==', 'John Patrick Admana', 'FrontDesk', 1),
('Chrisfrontdesk', '24apQePBGsENIQ3QUcpbJQ==', 'Christine Sandoval', 'FrontDesk', 1);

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



INSERT INTO RoomTypes (RoomTypeName, Description, PricePerNight, MaxOccupancy) VALUES
('Single', 'Single bed room with basic amenities', 4350.00, 1),
('Studio', 'Compact room with kitchenette and workspace', 5510.00, 1),
('Twin', 'Two single beds, perfect for friends', 6380.00, 2),
('Double', 'Double bed room with city view', 6960.00, 2),
('Deluxe', 'Premium room with ocean view and balcony', 10440.00, 3),
('Family', 'Large room with multiple beds for families', 11600.00, 5),
('Suite', 'Luxury suite with living area and kitchenette', 14500.00, 4),
('Honeymoon Suite', 'Romantic suite with king bed and spa bath', 16240.00, 2);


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

INSERT INTO Services (ServiceName, Description, Price) VALUES
('Room Service', 'In-room dining service', 1467.50),
('Laundry', 'Laundry and dry cleaning service', 880.50),
('Mini Bar', 'In-room refreshments', 1761.00),
('Gym Access', '24-hour fitness center access', 880.50),
('Spa Treatment', 'Relaxing spa and massage services', 4696.00),
('Airport Transfer', 'Transportation to/from airport', 2935.00),
('Breakfast', 'Continental breakfast', 1174.00),
('Lunch', 'Lunch service', 2054.50),
('Dinner', 'Dinner service', 2641.50),
('Wi-Fi Premium', 'High-speed internet access', 587.00),
('Parking', 'Secure parking service', 880.50);

--INSERT INTO Reservations (GuestID, RoomID, CheckInDate, CheckOutDate, Status, CreatedBy) VALUES
--(1, 1, '2025-11-10', '2025-11-13', 'Confirmed', 2),
--(2, 5, '2025-11-12', '2025-11-16', 'Confirmed', 2),
--(3, 10, '2025-11-05', '2025-11-07', 'CheckedIn', 3),
--(4, 15, '2025-10-28', '2025-10-31', 'CheckedOut', 2),
--(5, 20, '2025-11-15', '2025-11-18', 'Pending', 3);