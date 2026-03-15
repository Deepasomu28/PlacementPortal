
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetProductsList]
GO

/*
EXEC PRO_GetProductsList 
    @Token = '', 
    @DosageForm = 'Tablet', @UserId = 1030;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetProductsList]
(
    @Token      VARCHAR(1000) = '',
    @DosageForm VARCHAR(100) = NULL,
	@UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    -- Validate token
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    SELECT 1 AS Status, 'Products list fetched successfully' AS Message;

    SELECT 
        Id AS ProductId,
        ProductName = 
            RTRIM(
                LTRIM(
                    ISNULL(BrandName, '') + ' ' + 
                    ISNULL(CombinationName, '') + ' ' + 
                    ISNULL(Strength, '')
                )
            ),
        DosageForm
    FROM dbo.Products
    WHERE IsDeleted = 0
	AND CreatedBy = @UserId
      AND (@DosageForm IS NULL OR DosageForm = @DosageForm);
END
GO

   