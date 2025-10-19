CREATE PROCEDURE sp_GetGuestsByFilter
    @ColumnName NVARCHAR(128),
    @FilterValue NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        GuestID,
        FirstName,
        MiddleName,
        LastName,
        DateOfBirth,
        Sex,
        Phone,
        PhoneCode,
        Email,
        Address
    FROM
        Guests
    WHERE
        1 = CASE
            WHEN @ColumnName = 'Sex' AND Sex = @FilterValue THEN 1
            WHEN @ColumnName = 'PhoneCode' AND PhoneCode = @FilterValue THEN 1
            WHEN @ColumnName = 'YearOfBirth' AND YEAR(DateOfBirth) = TRY_CAST(@FilterValue AS INT) THEN 1
            ELSE 0
        END;
END