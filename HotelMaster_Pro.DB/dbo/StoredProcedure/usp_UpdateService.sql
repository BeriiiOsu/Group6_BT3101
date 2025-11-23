CREATE PROCEDURE [dbo].[usp_UpdateService]
	@ServiceID INT,
	@ServiceName VARCHAR(50),
	@ServiceCategory VARCHAR(50),
	@Description TEXT,
	@Price DECIMAL(10, 2)
AS
BEGIN
	SET NOCOUNT ON;
		UPDATE [dbo].[Services]
		SET 
			ServiceName = @ServiceName,
			ServiceCategory = @ServiceCategory,
			[Description] = @Description,
			Price = @Price
		WHERE 
			ServiceID = @ServiceID;

		RETURN 0;
END