
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetALLStocks]
GO

/*

EXEC PRO_GetALLStocks @Token = '', @UserId = 1080;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetALLStocks]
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
    SELECT 1 AS Status, 'Stocks fetched successfully' AS Message;

    /* -------- FETCH PRODUCTS -------- */
   /* -------- FETCH ONLY AVAILABLE PRODUCTS -------- */
SELECT 
    P.Id AS ProductId,

    ProductName = RTRIM(
        LTRIM(
            ISNULL(P.BrandName, '') + ' ' + 
            ISNULL(P.CombinationName, '') + ' ' + 
            ISNULL(P.Strength, '')
        )
    ),

    TotalQuantity = SUM(ISNULL(S.TotalQuantity, 0)),

    RetailPrice = MAX(ISNULL(S.RetailPrice, 0))

FROM Stock S
INNER JOIN dbo.Products P 
    ON P.Id = S.ProductId

WHERE p.IsDeleted = 0 AND S.IsDeleted = 0
  AND P.Status = 'Active'
  AND P.CreatedBy IN (SELECT Id FROM @UserList)

GROUP BY 
    P.Id,
    P.BrandName,
    P.CombinationName,
    P.Strength

HAVING SUM(ISNULL(S.Quantity, 0)) > 0 

ORDER BY ProductName;

END
GO
