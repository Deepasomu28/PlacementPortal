
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_ProductDetail]
GO

/*
EXEC PRO_ProductDetail 
    @Token = '',
    @PharmacyId = 21, 
    @AgencyId = 1070, 
    @ProductId = 204;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_ProductDetail]
(
    @Token       VARCHAR(1000) = '',
    @PharmacyId  BIGINT = 0,
    @AgencyId    BIGINT = 0,
    @ProductId   BIGINT = 0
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

    IF EXISTS (SELECT 1 FROM Products WHERE Id = @ProductId AND IsDeleted = 0)
    BEGIN
        SELECT 1 AS Status, 'Product detail fetched successfully' AS Message;

        SELECT 
            P.Id,
            (P.BrandName + ' ' + P.CombinationName) AS ProductName,
            P.BrandName,
            P.CombinationName,
            P.DosageForm,
            P.SKU,
            P.ProductImage,
            P.Status,
			P.Strength,
			P.TherapeuticArea,
			ISNULL(TQS.TotalQuantitySold, 0) AS TotalQuantitySold,  
            CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
            ISNULL(totalcalc.TotalReviews, 0) AS TotalReviews,
            CASE WHEN W.Id IS NOT NULL THEN 1 ELSE 0 END AS WishList,
            P.CreatedOn,
            P.ModifiedOn AS UpdatedOn,
            P.Description,
            SUP.CompanyName AS Manufacturer,
            SE.UserId AS AgencyId,
            SE.CompanyName,
            SE.LicenseImage AS AgencyLicenseImage,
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
            ST.ItemQuantity AS Stock,
            ST.IsReadyToSale,
			ST.BatchNumber,
			ST.MFD,
			ST.ExpiredDate,
			ST.Quantity AS QuantityPerUnit,
			ST.UOM,
			ST.WayOfSale,
            CASE 
                WHEN CI.Id IS NOT NULL THEN 1 
                ELSE 0 
            END AS IsOnCart,
            (
                SELECT 
                    R.Id AS ReviewId,
                    PH.PharmacyName,
                    R.Rating,
                    R.Comment,
                    R.ReviewDate
                FROM ProductReviews R
                INNER JOIN Pharmacy PH ON PH.Id = R.PharmacyId
                WHERE R.ProductId = P.Id AND R.IsDeleted = 0
                FOR JSON PATH
            ) AS Reviews,

            'Split' AS SplitData
        FROM Products P
        OUTER APPLY (
            SELECT TOP 1 
                S.SupplierId,       
                S.MRP,
                S.RetailPrice,
                S.ItemQuantity,
                S.IsReadyToSale,
				S.BatchNumber,
				S.MFD,
				S.ExpiredDate,
				S.UOM,
				S.Quantity,
				S.WayofSale
            FROM Stock S
            WHERE S.ProductId = P.Id 
              AND S.IsReadyToSale = 1
              AND S.IsDeleted = 0
            ORDER BY S.ModifiedOn DESC
        ) ST
        LEFT JOIN Supplier SUP ON SUP.Id = ST.SupplierId AND SUP.IsDeleted = 0
        LEFT JOIN Settings SE ON SE.UserId = @AgencyId AND SE.IsDeleted = 0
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
            AND W.PharmacyId = @PharmacyId 
            AND W.IsDeleted = 0
        LEFT JOIN CartItems CI 
            ON CI.ProductId = P.Id 
            AND CI.PharmacyId = @PharmacyId 
            AND CI.IsDeleted = 0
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
		   OUTER APPLY ( 
            SELECT COUNT(1) AS TotalQuantitySold     
            FROM MyOrderProducts MOP
            WHERE MOP.ProductId = P.Id
              AND MOP.IsDeleted = 0
        ) TQS
        WHERE P.Id = @ProductId 
          AND P.IsDeleted = 0 
          AND P.Status = 'Active';
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Product not found' AS Message;
    END
END
GO
