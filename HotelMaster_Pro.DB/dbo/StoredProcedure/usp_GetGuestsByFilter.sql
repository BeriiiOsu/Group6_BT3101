CREATE PROCEDURE [dbo].[usp_GetGuestsByFilter]
    @ColumnName NVARCHAR(128),
    @FilterValue NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        GuestID,
        FirstName,
        LastName,
        DateOfBirth,
        Gender,
        Phone,
        EmergencyContact,
        Email,
        Address
    FROM
        Guests
    WHERE
        1 = CASE
            WHEN @ColumnName = 'Gender' AND Gender = @FilterValue THEN 1
            WHEN @ColumnName = 'Phone' AND Phone = @FilterValue THEN 1
            WHEN @ColumnName = 'YearOfBirth' AND YEAR(DateOfBirth) = TRY_CAST(@FilterValue AS INT) THEN 1
            ELSE 0
        END;
END