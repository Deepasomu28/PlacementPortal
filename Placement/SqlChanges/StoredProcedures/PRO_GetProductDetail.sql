
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetProductDetail]
GO

/*

EXEC PRO_GetProductDetail @Token = '', @Id = 150, @UserId = 1029;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetProductDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT = 0,
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Products WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT 1 AS Status, 'Product detail fetched successfully' AS Message;

        SELECT 
            Id,
            BrandName,
            CombinationName,
            TherapeuticArea,
            SKU,
            DosageForm,
            Strength,
            Status,
            LowStockAlertThreshold,
            Description,
			ProductImage,
			'Split' AS SplitData
        FROM Products
        WHERE Id = @Id AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Product not found' AS Message;
    END
END
GO
