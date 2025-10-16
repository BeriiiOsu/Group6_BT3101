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