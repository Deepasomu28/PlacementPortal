
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_FetchAllProducts]
GO

/*

EXEC PRO_FetchAllProducts @Token = '', @UserId = 1029;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_FetchAllProducts]
(
    @Token  VARCHAR(1000) = '',
	@UserId     BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'Products fetched successfully' AS Message;

    SELECT 
        Id AS ProductId,
        ProductName = 
            RTRIM(
                LTRIM(
                    ISNULL(BrandName, '') + ' ' + 
                    ISNULL(CombinationName, '') 
                )
            )
    FROM dbo.Products
    WHERE IsDeleted = 0
	AND CreatedBy = @UserId;
END
GO