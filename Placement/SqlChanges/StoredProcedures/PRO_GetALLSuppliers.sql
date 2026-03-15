
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetALLSuppliers]
GO

/*

EXEC PRO_GetALLSuppliers @Token = '', @UserId = 1000;
select * from supplier

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetALLSuppliers]
(
    @Token  VARCHAR(1000) = '',
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @IsValid BIT = 0,
        @OwnerUserId BIGINT;

    /* -------- TOKEN VALIDATION -------- */
    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    /* -------- OWNER IDENTIFICATION -------- */
    SELECT 
        @OwnerUserId =
            CASE 
                WHEN CreatedBy IS NULL THEN Id
                ELSE CreatedBy
            END
    FROM UserProfile
    WHERE Id = @UserId
      AND IsDeleted = 0;

    IF (@OwnerUserId IS NULL)
    BEGIN
        SELECT 0 AS Status, 'Invalid User' AS Message;
        RETURN;
    END

    /* -------- USER HIERARCHY -------- */
    DECLARE @UserList TABLE (Id BIGINT PRIMARY KEY);

    -- Insert owner
    INSERT INTO @UserList (Id)
    VALUES (@OwnerUserId);

    DECLARE @RowsInserted INT = 1;

    WHILE (@RowsInserted > 0)
    BEGIN
        INSERT INTO @UserList (Id)
        SELECT U.Id
        FROM UserProfile U
        INNER JOIN @UserList UL ON U.CreatedBy = UL.Id
        WHERE U.IsDeleted = 0
          AND NOT EXISTS (
                SELECT 1 
                FROM @UserList X 
                WHERE X.Id = U.Id
          );

        SET @RowsInserted = @@ROWCOUNT;
    END

    /* -------- SUCCESS MESSAGE -------- */
    SELECT 1 AS Status, 'Suppliers fetched successfully' AS Message;

    /* -------- FETCH SUPPLIERS -------- */
    SELECT 
        S.Id AS SupplierId,
        S.CompanyName,
        RTRIM(
            COALESCE(S.AddressLine1 + ', ', '') +
            COALESCE(S.City + ', ', '') +
            COALESCE(S.State + ', ', '') +
            COALESCE(S.Country + ' - ', '') +
            COALESCE(S.ZipCode, '')
        ) AS Location
    FROM dbo.Supplier S
    WHERE S.IsDeleted = 0
      AND S.Status = 'Active'
      AND S.CreatedBy IN (SELECT Id FROM @UserList)
    ORDER BY S.CompanyName;
END
GO

