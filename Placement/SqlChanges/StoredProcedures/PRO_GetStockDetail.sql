
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetStockDetail]
GO

/*
EXEC PRO_GetStockDetail @Token = '', @Id =51, @UserId = 1029;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetStockDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT,
    @UserId BIGINT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status,'Invalid token' AS Message;
        RETURN;
    END

IF EXISTS (
        SELECT 1
        FROM dbo.Stock s
        INNER JOIN dbo.Products p ON s.ProductId = p.Id
        WHERE s.Id = @Id
          AND s.IsDeleted = 0
    )    
    BEGIN
        SELECT 1 AS Status, 'Stock detail fetched successfully' AS Message;

		SELECT  
			s.Id, 
			s.ProductId, 
			CONCAT(p.BrandName, ' - ', p.CombinationName) AS ProductName,
			s.SupplierId, 
			sp.CompanyName,
			s.BatchNumber, 
			s.UOM, 
			s.Quantity, 
			s.ItemQuantity,
			s.TotalQuantity,
			s.WayofSale, 
			s.Location, 
			s.MFD, 
			s.ExpiredDate, 
			s.Description,
			s.PurchaseRate, 
			s.RetailPrice, 
			s.MRP,
			s.IsReadyToSale
		FROM dbo.Stock s
		INNER JOIN dbo.Products p ON s.ProductId = p.Id
		INNER JOIN dbo.Supplier sp ON s.SupplierId = sp.Id  
		WHERE s.Id = @Id 
		AND s.IsDeleted = 0;

    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Stock not found' AS Message;
    END
END
GO
