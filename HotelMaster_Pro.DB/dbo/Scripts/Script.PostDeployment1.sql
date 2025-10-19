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

INSERT INTO [dbo].[Guests] (FirstName, MiddleName, LastName, DateOfBirth, Sex, [Address], Email, PhoneCode, Phone) VALUES
('Edemer', 'Clarence', 'Rodriguez', '2005-08-18', 'Male', 'Duhatan, Balayan', 'edemer.rodriguez@gmail.com', 'Philippines +63', '9123456789'),
('Maria', 'Santos', 'Dela Cruz', '1990-05-15', 'Female', '123 Rizal Ave, Manila', 'maria.delacruz@yahoo.com', 'Philippines +63', '9278765432'),
('John', 'Reyes', 'Garcia', '1988-11-22', 'Male', '456 Mabini St, Quezon City', 'john.garcia88@outlook.ph', 'Philippines +63', '9171122334'),
('Sofia', 'Lim', 'Bautista', '2001-02-10', 'Female', '789 Bonifacio Drive, Makati', 'sofia.bautista01@gmail.com', 'Philippines +63', '9985554433'),
('Luis', 'Gonzales', 'Ramos', '1995-07-30', 'Male', '101 Aguinaldo Hwy, Cebu City', 'luis.ramos95@yahoo.com', 'Philippines +63', '9087651234'),
('Isabella', 'Tan', 'Villanueva', '1999-09-05', 'Female', '212 Mabuhay Rd, Davao City', 'isabella.v@gmail.com', 'Philippines +63', '9398877665'),
('Carlos', 'Cruz', 'Mercado', '1985-03-12', 'Male', '333 Sampaguita Ln, Pasig', 'carlos.mercado@outlook.ph', 'Philippines +63', '9201239876'),
('Camila', 'Mendoza', 'Fernandez', '2003-12-25', 'Female', '444 Katipunan Ave, Taguig', 'camila.f@yahoo.com', 'Philippines +63', '9157894561'),
('Andres', 'Sy', 'Jimenez', '1979-06-18', 'Male', '555 Ayala Blvd, Mandaluyong', 'andres.jimenez79@gmail.com', 'Philippines +63', '9286543210'),
('Emilia', 'Lee', 'Perez', '1992-01-20', 'Female', '678 Shaw Blvd, Pasay', 'emilia.perez@yahoo.com', 'Philippines +63', '9189998877'),
('Miguel', 'Chua', 'Aquino', '1998-08-08', 'Male', '111 Session Road, Baguio', 'miguel.aquino@gmail.com', 'Philippines +63', '9451112233'),
('Andrea', 'Torres', 'Santos', '1994-04-14', 'Female', '222 Escolta St, Binondo', 'andrea.santos@outlook.ph', 'Philippines +63', '9063334455'),
('Mateo', 'Aquino', 'Lim', '2000-11-03', 'Male', '321 Magallanes St, Cebu', 'mateo.lim@gmail.com', 'Philippines +63', '9175556677'),
('Elena', 'Castillo', 'Tan', '1983-10-29', 'Female', '432 Colon St, Davao', 'elena.tan83@yahoo.com', 'Philippines +63', '9997778899'),
('Fernando', 'Ramos', 'Gonzales', '1996-07-01', 'Male', '543 Burgos St, Vigan', 'fernando.g@gmail.com', 'Philippines +63', '9279990011'),
('Ana', 'Garcia', 'Reyes', '2002-05-21', 'Female', '654 P. del Rosario, Iloilo', 'ana.reyes@outlook.ph', 'Philippines +63', '9191122334'),
('Ricardo', NULL, 'Dizon', '1980-09-17', 'Male', '765 Lacson St, Bacolod', 'ricardo.dizon@yahoo.com', 'Philippines +63', '9212233445'),
('Gabriela', 'Yap', 'Soriano', '1993-02-28', 'Female', '876 Magsaysay Ave, Naga', 'gabriela.soriano@gmail.com', 'Philippines +63', '9333344556'),
('Diego', 'Salazar', 'Tolentino', '1997-12-11', 'Male', '987 Rizal St, Legazpi', 'diego.t@yahoo.com', 'Philippines +63', '9474455667'),
('Victoria', 'Santiago', 'Corpuz', '1989-11-09', 'Female', '109 Osmeña Blvd, Zamboanga', 'victoria.corpuz@gmail.com', 'Philippines +63', '9265566778'),
('James', 'Anderson', 'Wilson', '1985-06-23', 'Male', '120 Broadway, New York', 'james.wilson@gmail.com', 'USA +1', '2125550199'),
('Olivia', 'Martinez', 'Miller', '1995-04-01', 'Female', '450 Rodeo Drive, Beverly Hills', 'olivia.miller@yahoo.com', 'USA +1', '3105550123'),
('Kenji', 'Sato', 'Tanaka', '1991-03-15', 'Male', '1-1 Chiyoda, Tokyo', 'kenji.tanaka@gmail.com', 'Japan +81', '9012345678'),
('Yuki', 'Ito', 'Yamamoto', '1998-10-02', 'Female', '2-3-1 Nishi-Shinjuku, Tokyo', 'yuki.yamamoto@yahoo.co.jp', 'Japan +81', '8087654321'),
('Wei', NULL, 'Chen', '1982-08-20', 'Male', '88 Nanjing Road, Shanghai', 'wei.chen@outlook.com', 'China +86', '13901234567'),
('Mei', 'Huang', 'Li', '2000-01-30', 'Female', '1 Wangfujing Street, Beijing', 'mei.li@gmail.com', 'China +86', '13811223344'),
('Liam', 'Smith', 'Jones', '1993-07-07', 'Male', '221B Baker Street, London', 'liam.jones@yahoo.co.uk', 'UK +44', '7911123456'),
('Charlotte', 'Brown', 'Williams', '1996-09-19', 'Female', '10 Downing Street, London', 'charlotte.w@gmail.com', 'UK +44', '7700900123'),
('Lucas', 'Silva', 'Santos', '1987-05-12', 'Male', 'Avenida Paulista 1578, São Paulo', 'lucas.santos@gmail.com', 'Brazil +55', '11987654321'),
('Isabelle', 'Ferreira', 'Oliveira', '1999-02-14', 'Female', 'Rua Augusta 200, São Paulo', 'isabelle.o@yahoo.com.br', 'Brazil +55', '21912345678'),
('Leo', 'Dubois', 'Martin', '1984-12-03', 'Male', '20 Avenue des Champs-Élysées, Paris', 'leo.martin@outlook.fr', 'France +33', '612345678'),
('Chloe', 'Bernard', 'Robert', '2002-11-25', 'Female', '1 Rue de la Paix, Paris', 'chloe.robert@gmail.com', 'France +33', '787654321'),
('Ben', 'Schmidt', 'Müller', '1978-01-01', 'Male', 'Unter den Linden 77, Berlin', 'ben.muller@yahoo.de', 'Germany +49', '17612345678'),
('Mia', 'Schneider', 'Fischer', '1990-10-10', 'Female', 'Kurfürstendamm 231, Berlin', 'mia.fischer@gmail.com', 'Germany +49', '15187654321'),
('Ethan', 'Tremblay', 'Gagnon', '1994-06-30', 'Male', '1000 de la Gauchetière, Montreal', 'ethan.gagnon@outlook.com', 'Canada +1', '5145550150'),
('Ava', 'Roy', 'Leblanc', '1997-08-16', 'Female', '333 Bay Street, Toronto', 'ava.leblanc@gmail.com', 'Canada +1', '4165550189'),
('Jack', 'Wilson', 'Thompson', '1986-04-22', 'Male', '48 Pirrama Rd, Sydney', 'jack.thompson@yahoo.com.au', 'Australia +61', '491570123'),
('Isla', 'White', 'Harris', '1992-03-27', 'Female', '1 Macquarie St, Sydney', 'isla.harris@gmail.com', 'Australia +61', '401234567'),
('Aarav', 'Kumar', 'Singh', '1990-09-09', 'Male', 'Marine Drive, Mumbai', 'aarav.singh@gmail.com', 'India +91', '9820098200'),
('Saanvi', 'Patel', 'Shah', '1999-05-05', 'Female', 'Connaught Place, New Delhi', 'saanvi.shah@yahoo.in', 'India +91', '9910099100'),
('Paolo', 'Rossi', 'Romano', '1981-07-21', 'Male', 'Via del Corso 1, Rome', 'paolo.romano@gmail.com', 'Italy +39', '3331234567'),
('Giulia', 'Conti', 'Ferrari', '1995-12-01', 'Female', 'Piazza Navona 2, Rome', 'giulia.ferrari@outlook.it', 'Italy +39', '3487654321'),
('Javier', 'García', 'Rodriguez', '1988-02-17', 'Male', 'Gran Vía 28, Madrid', 'javier.r@gmail.com', 'Spain +34', '612345678'),
('Lucia', 'Fernandez', 'Lopez', '2001-06-08', 'Female', 'Paseo de la Castellana, Madrid', 'lucia.lopez@yahoo.es', 'Spain +34', '687654321'),
('Min-jun', 'Kim', 'Lee', '1993-11-30', 'Male', '1 Teheran-ro, Gangnam-gu, Seoul', 'minjun.lee@gmail.com', 'South Korea +82', '1012345678'),
('Seo-yeon', 'Park', 'Choi', '1998-04-12', 'Female', '88 Sejong-daero, Jung-gu, Seoul', 'seoyeon.choi@naver.com', 'South Korea +82', '1087654321'),
('Mohammed', NULL, 'Ali', '1985-01-25', 'Male', 'Sheikh Zayed Road, Dubai', 'mohammed.ali@gmail.com', 'UAE +971', '501234567'),
('Fatima', 'Hassan', 'Ahmed', '1996-08-03', 'Female', 'Jumeirah Beach Road, Dubai', 'fatima.ahmed@outlook.com', 'UAE +971', '557654321'),
('Ivan', 'Ivanov', 'Petrov', '1980-05-09', 'Male', 'Tverskaya Street 4, Moscow', 'ivan.petrov@yandex.ru', 'Russia +7', '9161234567'),
('Anastasia', 'Smirnova', 'Kuznetsova', '1994-07-28', 'Female', 'Red Square 1, Moscow', 'anastasia.k@mail.ru', 'Russia +7', '9267654321');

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