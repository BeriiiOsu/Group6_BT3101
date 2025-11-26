CREATE PROCEDURE [dbo].[usp_AddService]
	@ServiceName VARCHAR(50),
    @ServiceCategory VARCHAR(50),
    @Description TEXT,
    @Price DECIMAL(10, 2),
    @ServiceStatus VARCHAR(20)
AS
BEGIN
	SET NOCOUNT ON;

        INSERT INTO [dbo].[Services]
            (ServiceName, ServiceCategory, [Description], Price, ServiceStatus)
        VALUES 
            (@ServiceName, @ServiceCategory, @Description, @Price, @ServiceStatus);
        RETURN 0
END