CREATE PROCEDURE [dbo].[usp_AddUser]
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @FullName VARCHAR(100),
    @Role VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON; 

    INSERT INTO dbo.Users 
        (Username, Password, FullName, Role)
    VALUES 
        (@Username, @Password, @FullName, @Role);
    
    RETURN 0;
END