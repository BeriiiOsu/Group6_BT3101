CREATE PROCEDURE [dbo].[usp_AddService]
	@ServiceName VARCHAR(50),
    @ServiceCategory VARCHAR(50),
    @Description TEXT,
    @Price DECIMAL(10, 2)
AS
BEGIN
	SET NOCOUNT ON;

        INSERT INTO [dbo].[Services]
            (ServiceName, ServiceCategory, [Description], Price)
        VALUES 
            (@ServiceName, @ServiceCategory, @Description, @Price);
        RETURN 0
END