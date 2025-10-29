CREATE PROCEDURE [dbo].[usp_UpdateUser]
    @UserID INT,
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @FullName VARCHAR(100),
    @Role VARCHAR(20),
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Users
    SET 
        Username = @Username,
        Password = @Password,
        FullName = @FullName,
        Role = @Role,
        IsActive = @IsActive
    WHERE 
        UserID = @UserID;
    
    RETURN 0;
END
GO