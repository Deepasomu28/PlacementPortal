
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAgencyProductDetail]
GO

/*

EXEC PRO_GetAgencyProductDetail @Token = '', @Id = 218, @AgencyId = 1081;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAgencyProductDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT = 0,
    @AgencyId BIGINT = 0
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

    IF EXISTS (SELECT 1 FROM Products WHERE Id = @Id AND IsDeleted = 0 AND CreatedBy = @AgencyId)
    BEGIN
        SELECT 1 AS Status, 'Product detail fetched successfully' AS Message;

        SELECT 
			P.Id,
			(P.BrandName + ' ' + P.CombinationName) AS ProductName,
			P.TherapeuticArea,
			P.SKU,
			P.DosageForm AS Category,
			P.Strength,
			P.ProductImage,
			P.Description,
			P.LowStockAlertThreshold,
			CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
            ISNULL(totalcalc.TotalReviews, 0) AS TotalReviews,
            CASE WHEN W.Id IS NOT NULL THEN 1 ELSE 0 END AS WishList,
			ISNULL(ST.MRP, 0) AS OriginalPrice,
            CASE 
                WHEN Disc.DiscountType = 'Percentage' 
                    THEN ROUND(ISNULL(ST.MRP,0) - (ISNULL(ST.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0), 2)
                WHEN Disc.DiscountType = 'INR'
                    THEN ROUND(ISNULL(ST.MRP,0) - ISNULL(Disc.DiscountAmount,0), 2)
                ELSE ISNULL(ST.RetailPrice, ISNULL(ST.MRP,0))
            END AS ActualPrice,
            ISNULL(Disc.DiscountType, 
                CASE 
                    WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
                        THEN 'Percentage'
                    ELSE NULL
                END
            ) AS DiscountType,
            CASE 
                WHEN Disc.DiscountType = 'Percentage' THEN ISNULL(Disc.DiscountAmount,0)
                WHEN Disc.DiscountType = 'INR' THEN ISNULL(Disc.DiscountAmount,0)
                ELSE 
                    CASE WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
                        THEN ROUND(((ISNULL(ST.MRP,0) - ISNULL(ST.RetailPrice,0)) / ISNULL(ST.MRP,0)) * 100.0, 2)
                        ELSE 0 END
            END AS DiscountPercentage,
		    ISNULL(distcalc.TotalDistributed, 0) AS TotalDistributed,
			ISNULL(distcalc.TotalRevenue, 0) AS TotalRevenue,
			P.Status,
			SUP.CompanyName AS Manufacturer,
			ST.ExpiredDate,
			ST.UOM,
			ST.ItemQuantity AS Stock,
			ST.Quantity AS QuantityPerUnit,
			(ST.ItemQuantity * ST.Quantity) AS TotalQuantity,
			ST.WayofSale,
			ST.MFD,
			ST.PurchaseRate,
			ST.RetailPrice,
			ST.MRP,
			ST.BatchNumber,
			ST.IsReadyToSale,
			'Split' AS SplitData
			FROM Products P
			OUTER APPLY (
				SELECT TOP 1 
					S.SupplierId,       
					S.MRP,
					S.RetailPrice,
					S.Quantity,
					S.UOM,
					S.ItemQuantity,
					S.WayofSale,
					S.MFD,
					S.PurchaseRate,
					S.ExpiredDate,
					S.IsReadyToSale,
					S.BatchNumber
				FROM Stock S
				WHERE S.ProductId = P.Id 
				  AND S.IsDeleted = 0
				ORDER BY S.ModifiedOn DESC
			) ST
			LEFT JOIN Supplier SUP ON SUP.Id = ST.SupplierId AND SUP.IsDeleted = 0
			OUTER APPLY (
				SELECT TOP 1 
					D.DiscountType,
					D.DiscountAmount
				FROM Discount D
				WHERE D.IsActive = 1 
				  AND D.IsDeleted = 0
				  AND GETDATE() BETWEEN D.StartDate AND D.EndDate
				  AND (D.DiscountFor = 'All' OR D.DosageForm = P.DosageForm)
				  AND D.CreatedBy = @AgencyId
				ORDER BY D.Id DESC
			) Disc
		LEFT JOIN WishList W 
            ON W.ProductId = P.Id 
            AND W.AgencyId = @AgencyId 
            AND W.IsDeleted = 0
        OUTER APPLY (
            SELECT 
                AVG(CAST(R.Rating AS DECIMAL(10,2))) AS AvgRating
            FROM ProductReviews R
            WHERE R.ProductId = P.Id 
              AND R.IsDeleted = 0
        ) avgcalc
        OUTER APPLY (
            SELECT COUNT(1) AS TotalReviews
            FROM ProductReviews R2
            WHERE R2.ProductId = P.Id 
              AND R2.IsDeleted = 0
        ) totalcalc
		OUTER APPLY
		(
			SELECT  
				SUM(OP.Quantity) AS TotalDistributed,
				SUM(OP.Quantity * OP.DiscountedPrice) AS TotalRevenue
			FROM MyOrderProducts OP
			INNER JOIN MyOrders O ON O.Id = OP.OrderId
			WHERE 
				OP.ProductId = P.Id
				AND OP.IsDeleted = 0
				AND O.AgencyId = @AgencyId
				AND O.IsDeleted = 0
		) distcalc
		WHERE P.Id = @Id 
		AND P.IsDeleted = 0
		AND P.CreatedBy = @AgencyId
			
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Product not found' AS Message;
    END
END
GO
