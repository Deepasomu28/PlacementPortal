
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetProductCategoryList]
GO

/*
EXEC PRO_GetProductCategoryList
    @Token = '',
    @AgencyId = 1029,
    @TherapeuticArea = 'Supplements / Pediatrics';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetProductCategoryList]
(
    @Token            VARCHAR(1000) = '',
    @AgencyId           BIGINT = 0,
    @TherapeuticArea  VARCHAR(255) = ''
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


    SELECT 1 AS Status, 'Success' AS Message;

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
			P.Status,
        COUNT(*) OVER() AS TotalCount
		FROM Products P
			OUTER APPLY (
				SELECT TOP 1       
					S.MRP,
					S.RetailPrice
				FROM Stock S
				WHERE S.ProductId = P.Id 
				  AND S.IsDeleted = 0
				ORDER BY S.ModifiedOn DESC
			) ST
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
    WHERE  P.IsDeleted = 0
		AND P.Status = 'Active'
		AND P.CreatedBy = @AgencyId
      AND TherapeuticArea = @TherapeuticArea;  
END
GO
