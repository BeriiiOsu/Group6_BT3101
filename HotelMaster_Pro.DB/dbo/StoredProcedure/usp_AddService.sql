CREATE PROCEDURE [dbo].[usp_AddService]
	@ServiceName VARCHAR(50),
    @Description TEXT,
    @Price DECIMAL(10, 2)
AS
BEGIN
	SET NOCOUNT ON;

        INSERT INTO [dbo].[Services]
            (ServiceName, [Description], Price)
        VALUES 
            (@ServiceName, @Description, @Price);
        RETURN 0
END