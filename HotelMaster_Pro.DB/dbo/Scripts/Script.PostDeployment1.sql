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