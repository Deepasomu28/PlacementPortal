
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAgencyDetail]
GO

/*
EXEC PRO_GetAgencyDetail 
    @Token = '', 
    @Id = 1079, 
    @PharmacyId = 47;
*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAgencyDetail]
(
    @Token      VARCHAR(1000) = '',
    @Id         BIGINT = 0,
    @PharmacyId BIGINT = 0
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

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Pharmacy 
        WHERE Id = @PharmacyId AND IsDeleted = 0
    )
    BEGIN
        SELECT 0 AS Status, 'Invalid PharmacyId' AS Message;
        RETURN;
    END;

IF EXISTS (
    SELECT 1 
    FROM UserProfile U
    LEFT JOIN Settings S ON S.UserId = U.Id AND S.IsDeleted = 0
    WHERE U.Id = @Id AND U.IsDeleted = 0
)
    BEGIN
        SELECT 1 AS Status, 'Agency detail fetched successfully' AS Message;

        SELECT
            U.Id,
            U.Name AS UserName,
            U.Email,
            U.Phone,
            U.IsActive,
			U.ProfilePic,
			S.AddressLine1,
			S.AddressLine2,
			S.City,
			S.State,
			S.Country,
			S.ZipCode,
			CASE 
				WHEN ISNULL(S.AddressLine1, '') <> '' 
					THEN CONCAT(
						S.AddressLine1,
						CASE WHEN ISNULL(S.City, '') <> '' THEN ', ' + S.City ELSE '' END,
						CASE WHEN ISNULL(S.State, '') <> '' THEN ', ' + S.State ELSE '' END,
						CASE WHEN ISNULL(S.Country, '') <> '' THEN ', ' + S.Country ELSE '' END,
						CASE WHEN ISNULL(S.ZipCode, '') <> '' THEN ' - ' + S.ZipCode ELSE '' END
					)
				ELSE CONCAT(
						ISNULL(S.AddressLine2, ''),
						CASE WHEN ISNULL(S.City, '') <> '' THEN ', ' + S.City ELSE '' END,
						CASE WHEN ISNULL(S.State, '') <> '' THEN ', ' + S.State ELSE '' END,
						CASE WHEN ISNULL(S.Country, '') <> '' THEN ', ' + S.Country ELSE '' END,
						CASE WHEN ISNULL(S.ZipCode, '') <> '' THEN ' - ' + S.ZipCode ELSE '' END
					)
			END AS Address,
            S.CompanyName,
			CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
			ISNULL(totalcalc.TotalReviews, 0) AS TotalReviews,
			CASE 			
				WHEN JA.Status = 'Rejected' THEN 'Rejected'
				WHEN JA.Status = 'Approved' THEN 'Approved'
				WHEN JA.Status = 'Pending' THEN 'Pending'
                ELSE 'Not Joined'
            END AS RelationStatus,
		    S.ContactPersonName,
		    S.SupportEmail,
		    S.SupportContactNo,
		    S.Logo,
		    S.LicenseImage,	
            S.LicenseNumber,
            S.UserId,
			(
				SELECT COUNT(1)
				FROM Products P
				WHERE P.CreatedBy = U.Id
				  AND P.IsDeleted = 0
				  AND P.Status = 'Active'
				  AND EXISTS (
						SELECT 1
						FROM Stock ST
						WHERE ST.ProductId = P.Id
						  AND ST.IsDeleted = 0
						  AND ST.IsReadyToSale = 1
				  )
			) AS TotalProducts,
            (
			SELECT 
				P.Id AS ProductId,
				(P.BrandName + ' ' + P.CombinationName) AS ProductName,
				P.ProductImage,
				P.DosageForm AS Category,
				P.Status,
				CAST(ISNULL(AVG(RV.Rating), 0) AS DECIMAL(10,2)) AS Rating,
				COUNT(RV.Id) AS TotalReviews,
				CASE WHEN W.Id IS NOT NULL THEN 1 ELSE 0 END AS WishList,
				MAX(SUP.CompanyName) AS Manufacturer,
                MAX(S.MRP) AS OriginalPrice,
                    CASE 
                        WHEN MAX(Disc.DiscountType) = 'Percentage' 
                            THEN ROUND(MAX(S.MRP) - (MAX(S.MRP) * MAX(Disc.DiscountAmount) / 100.0), 2)
                        WHEN MAX(Disc.DiscountType) = 'INR'
                            THEN ROUND(MAX(S.MRP) - MAX(Disc.DiscountAmount), 2)
                        ELSE ISNULL(MAX(S.RetailPrice), MAX(S.MRP))
                    END AS ActualPrice,
                    ISNULL(MAX(Disc.DiscountType), 
                        CASE 
                            WHEN MAX(S.MRP) > 0 AND MAX(S.RetailPrice) < MAX(S.MRP)
                                THEN 'Percentage'
                            ELSE NULL
                        END
                    ) AS DiscountType,

                    CASE 
                        WHEN MAX(Disc.DiscountType) = 'Percentage' THEN MAX(Disc.DiscountAmount)
                        WHEN MAX(Disc.DiscountType) = 'INR' THEN MAX(Disc.DiscountAmount)
                        ELSE 
                            CASE WHEN MAX(S.MRP) > 0 AND MAX(S.RetailPrice) < MAX(S.MRP)
                                THEN ROUND(((MAX(S.MRP) - MAX(S.RetailPrice)) / MAX(S.MRP)) * 100.0, 2)
                                ELSE 0 END
                    END AS DiscountPercentage,
				CASE WHEN EXISTS (
                        SELECT 1 
                        FROM CartItems CI 
                        INNER JOIN Cart C ON CI.CartId = C.Id 
                        WHERE CI.ProductId = P.Id
						 AND CI.IsDeleted = 0
                          AND C.PharmacyId = @PharmacyId 
                          AND C.IsDeleted = 0
						  AND C.Status = 'Active'
                    ) THEN 1 ELSE 0 END AS IsOnCart
                FROM Products P
                CROSS APPLY (
                    SELECT TOP 1 
                        ST.SupplierId,
                        ST.MRP,
                        ST.RetailPrice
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
                      AND D.CreatedBy = U.Id
                    ORDER BY D.Id DESC
                ) Disc
                LEFT JOIN WishList W ON W.ProductId = P.Id AND W.AgencyId = U.Id AND W.PharmacyId = @PharmacyId AND W.IsDeleted = 0
                LEFT JOIN ProductReviews RV ON RV.ProductId = P.Id AND RV.IsDeleted = 0
                WHERE P.IsDeleted = 0 
                  AND P.CreatedBy = U.Id 
                  AND P.Status = 'Active'
                GROUP BY 
					P.Id, P.BrandName, P.CombinationName, P.ProductImage, 
                    P.DosageForm, P.Status, W.Id
			FOR JSON PATH
		) AS Products,
            'Split' AS SplitData
        FROM UserProfile U
        LEFT JOIN Settings S ON S.UserId = U.Id AND S.IsDeleted = 0
		LEFT JOIN JoinAgency JA ON JA.AgencyId = U.Id AND JA.PharmacyId = @PharmacyId AND JA.IsDeleted = 0
		OUTER APPLY (
        SELECT 
            AVG(CAST(RV.Rating AS DECIMAL(10,2))) AS AvgRating
        FROM ProductReviews RV
        INNER JOIN Products P2 ON P2.Id = RV.ProductId AND P2.CreatedBy = U.Id
        WHERE RV.IsDeleted = 0
    ) avgcalc
    OUTER APPLY (
        SELECT COUNT(1) AS TotalReviews
        FROM ProductReviews RV2
        INNER JOIN Products P3 ON P3.Id = RV2.ProductId AND P3.CreatedBy = U.Id
        WHERE RV2.IsDeleted = 0
    ) totalcalc
        WHERE U.IsDeleted = 0 
          AND ISNULL(U.isAdmin, 0) = 1 
          AND U.Id = @Id;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Agency not found' AS Message;
    END
END
GO