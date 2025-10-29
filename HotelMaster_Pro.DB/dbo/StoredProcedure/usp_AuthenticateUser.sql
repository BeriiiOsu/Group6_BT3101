CREATE PROCEDURE [dbo].[usp_AuthenticateUser]
    @Username VARCHAR(50),
    @Password VARCHAR(255)
AS
BEGIN
    SELECT UserID, Username, FullName, Role, IsActive, CreatedDate
    FROM Users
    WHERE Username = @Username AND Password = @Password;
END