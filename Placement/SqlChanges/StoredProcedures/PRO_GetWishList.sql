
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_GetWishList]
GO

/*
EXEC PRO_GetWishList
    @Token = '',
    @PharmacyId = 21;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetWishList]
(
    @Token       VARCHAR(1000) = '',
    @PharmacyId  BIGINT = 0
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
    END;

    SELECT 1 AS Status, 'Success' AS Message;

    SELECT 
        W.Id AS WishListId,
		W.AgencyId,
        P.Id AS ProductId,
            RTRIM(LTRIM(
                ISNULL(P.BrandName, '') + ' ' + 
                ISNULL(P.CombinationName, '') + ' ' + 
                ISNULL(P.Strength, '')
        )) AS ProductName,
        P.Strength,
        P.ProductImage,
		P.DosageForm AS Category,
		SUP.CompanyName AS Manufacturer,
		S.UOM,
		S.Quantity AS QuantityPerUnit,
		CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
		ISNULL((SELECT COUNT(1) 
        FROM ProductReviews r2 
        WHERE r2.ProductId = P.Id
         AND r2.IsDeleted = 0), 0) AS TotalReviews,
        ISNULL(S.MRP,0) AS OriginalPrice,
        CASE 
            WHEN Disc.DiscountType = 'Percentage' 
                THEN ROUND(ISNULL(S.MRP,0) - (ISNULL(S.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0), 2)
            WHEN Disc.DiscountType = 'INR'
                THEN ROUND(ISNULL(S.MRP,0) - ISNULL(Disc.DiscountAmount,0), 2)
            ELSE ISNULL(S.RetailPrice, ISNULL(S.MRP,0))
        END AS ActualPrice,                            
        ISNULL(Disc.DiscountType, 
            CASE 
                WHEN ISNULL(S.MRP,0) > 0 AND ISNULL(S.RetailPrice,0) < ISNULL(S.MRP,0)
                    THEN 'Percentage'
                ELSE NULL
            END
        ) AS DiscountType,
        CASE 
            WHEN Disc.DiscountType = 'Percentage' THEN ISNULL(Disc.DiscountAmount,0)
            WHEN Disc.DiscountType = 'INR' THEN ISNULL(Disc.DiscountAmount,0)
            ELSE 
                CASE WHEN ISNULL(S.MRP,0) > 0 AND ISNULL(S.RetailPrice,0) < ISNULL(S.MRP,0)
                    THEN ROUND(((ISNULL(S.MRP,0) - ISNULL(S.RetailPrice,0)) / ISNULL(S.MRP,0)) * 100.0, 2)
                    ELSE 0 END
        END AS DiscountPercentage,
        CASE 
            WHEN EXISTS (
                SELECT 1 
                FROM CartItems CI 
                INNER JOIN Cart C ON CI.CartId = C.Id 
                WHERE CI.ProductId = P.Id 
                  AND C.PharmacyId = @PharmacyId 
                  AND C.IsDeleted = 0
            ) THEN 1 ELSE 0 
        END AS IsInCart,
        COUNT(*) OVER() AS TotalCount
    FROM WishList W
    INNER JOIN Products P ON W.ProductId = P.Id
    OUTER APPLY (
		SELECT TOP 1 
            ST.SupplierId,  
            ST.MRP,
            ST.RetailPrice,
			ST.UOM,
			ST.Quantity
        FROM Stock ST
        WHERE ST.ProductId = P.Id
          AND ST.IsDeleted = 0
          AND ST.IsReadyToSale = 1
        ORDER BY ST.Id DESC
    ) S
	LEFT JOIN Supplier SUP ON SUP.Id = S.SupplierId AND SUP.IsDeleted = 0 
    OUTER APPLY (
        SELECT TOP 1 
            D.DiscountType,
            D.DiscountAmount
        FROM Discount D
        WHERE D.IsActive = 1 
          AND D.IsDeleted = 0
          AND GETDATE() BETWEEN D.StartDate AND D.EndDate
          AND (D.DiscountFor = 'All' OR D.DosageForm = P.DosageForm)
          AND D.CreatedBy = W.AgencyId
        ORDER BY D.Id DESC
    ) Disc 
	OUTER APPLY (
            SELECT 
                AVG(CAST(r.Rating AS DECIMAL(10,2))) AS AvgRating
            FROM ProductReviews r
            WHERE r.ProductId = P.Id 
              AND r.IsDeleted = 0
        ) avgcalc
    WHERE
     W.IsDeleted = 0
      AND P.IsDeleted = 0
      AND W.PharmacyId = @PharmacyId;

END
GO
