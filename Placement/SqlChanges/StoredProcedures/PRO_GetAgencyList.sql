
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAgencyList]
GO

/*
EXEC PRO_GetAgencyList 
    @Token = '',  
    @PharmacyId = 47;
*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAgencyList]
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

    IF NOT EXISTS (
        SELECT 1 FROM dbo.Pharmacy 
        WHERE Id = @PharmacyId AND IsDeleted = 0
    )
    BEGIN
        SELECT 0 AS Status, 'Invalid PharmacyId' AS Message;
        RETURN;
    END;

    SELECT 1 AS Status, 'Agencies fetched successfully' AS Message;

    -- Main query
    SELECT
        U.Id,
        U.Name AS UserName,
        U.Email,
        U.Phone,
        U.ProfilePic,
		U.AddressLine1,
		U.AddressLine2,
		U.City,
		U.State,
		U.Country,
		U.ZipCode,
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
			WHERE 
				P.CreatedBy = U.Id
				AND P.IsDeleted = 0
				AND P.Status = 'Active'
				AND EXISTS (
					SELECT 1
					FROM Stock ST
					WHERE ST.ProductId = P.Id
					  AND ST.IsDeleted = 0
					  AND ST.IsReadyToSale = 1
				)
		) AS TotalProducts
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
    WHERE 
        U.IsDeleted = 0 
        AND ISNULL(U.IsAdmin, 0) = 1;

END
GO
