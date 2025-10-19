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
('GaryAdmin', 'admin123', 'System Administrator', 'Admin', 1),
('PatrickAdmin', 'admin123', 'System Administrator', 'Admin', 1),
('ChrisAdmin', 'admin123', 'System Administrator', 'Admin', 1),
('Garyfrontdesk', 'front123', 'Gary Aguilar', 'FrontDesk', 1),
('Patrickfrontdesk', 'front123', 'John Patrick Admana', 'FrontDesk', 1),
('Chrisfrontdesk', 'front123', 'Christine Sandoval', 'FrontDesk', 1);

INSERT INTO RoomTypes (RoomTypeName, Description, PricePerNight, MaxOccupancy) VALUES
('Single', 'Single bed room with basic amenities', 75.00, 1),
('Studio', 'Compact room with kitchenette and workspace', 95.00, 1),
('Twin', 'Two single beds, perfect for friends', 110.00, 2),
('Double', 'Double bed room with city view', 120.00, 2),
('Deluxe', 'Premium room with ocean view and balcony', 180.00, 3),
('Family', 'Large room with multiple beds for families', 200.00, 5),
('Suite', 'Luxury suite with living area and kitchenette', 250.00, 4),
('Honeymoon Suite', 'Romantic suite with king bed and spa bath', 280.00, 2);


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
('Room Service', 'In-room dining service', 25.00),
('Laundry', 'Laundry and dry cleaning service', 15.00),
('Mini Bar', 'In-room refreshments', 30.00),
('Gym Access', '24-hour fitness center access', 15.00),
('Spa Treatment', 'Relaxing spa and massage services', 80.00),
('Airport Transfer', 'Transportation to/from airport', 50.00),
('Breakfast', 'Continental breakfast', 20.00),
('Lunch', 'Lunch service', 35.00),
('Dinner', 'Dinner service', 45.00),
('Wi-Fi Premium', 'High-speed internet access', 10.00),
('Parking', 'Secure parking service', 15.00);