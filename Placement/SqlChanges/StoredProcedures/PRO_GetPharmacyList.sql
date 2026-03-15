
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetPharmacyList]
GO

/*

EXEC PRO_GetPharmacyList
    @Token = '',
    @AgencyId = 1081,
    @Type = 'Approved'

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetPharmacyList]
(
    @Token      VARCHAR(1000) = '',
    @AgencyId   BIGINT = 0,
    @Type       VARCHAR(50) = ''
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
    END;

    IF @Type = 'Approved'
    BEGIN
        SELECT 1 AS Status, 'Success' AS Message;

        SELECT 
            P.Id AS PharmacyId,
            P.PharmacyName,
			P.OwnerName,
			P.ContactNumber,
			P.DrugLicense,
			P.Email,
		    P.ProfileImage,
			P.GSTNumber,
			JA.ModifiedOn AS JoinedOn,
			(A.AddressLine1 + ', ' + A.State) AS Address,
			ISNULL(ordercalc.TotalOrders, 0) AS TotalOrders,
			ISNULL(ordercalc.MonthlyTotalOrders, 0) AS MonthlyTotalOrders
        FROM Pharmacy P
        INNER JOIN JoinAgency JA ON JA.PharmacyId = P.Id
        LEFT JOIN Address A ON A.PharmacyId = P.Id AND A.IsDeleted = 0 AND A.IsDefault = 1
		OUTER APPLY
		(
			SELECT  
				COUNT(1) AS TotalOrders,
				SUM(CASE 
						WHEN MONTH(O.CreatedOn) = MONTH(GETDATE()) 
						 AND YEAR(O.CreatedOn) = YEAR(GETDATE()) 
						THEN 1 ELSE 0 
					END) AS MonthlyTotalOrders
			FROM MyOrders O
			WHERE 
				O.AgencyId = @AgencyId
				AND O.PharmacyId = P.Id
				AND O.IsDeleted = 0
		) ordercalc
        WHERE JA.AgencyId = @AgencyId
          AND JA.Status = 'Approved'
		    AND JA.IsDeleted = 0
          AND P.IsDeleted = 0;
    END
    ELSE IF @Type = 'Pending'
    BEGIN
        SELECT 1 AS Status, 'Success' AS Message;

        SELECT 
            P.Id AS PharmacyId,
            P.PharmacyName,
			P.OwnerName,
			P.ContactNumber,
			P.Email,
			P.ProfileImage,
			P.GSTNumber,
			P.DrugLicense,
			JA.ModifiedOn AS JoinedOn,
			(A.AddressLine1 + ', ' + A.State) AS Address,
			ISNULL(ordercalc.TotalOrders, 0) AS TotalOrders,
			ISNULL(ordercalc.MonthlyTotalOrders, 0) AS MonthlyTotalOrders
        FROM Pharmacy P
        INNER JOIN JoinAgency JA ON JA.PharmacyId = P.Id
        LEFT JOIN Address A ON A.PharmacyId = P.Id AND A.IsDeleted = 0 AND A.IsDefault = 1
		OUTER APPLY
		(
			SELECT  
				COUNT(1) AS TotalOrders,
				SUM(CASE 
						WHEN MONTH(O.CreatedOn) = MONTH(GETDATE()) 
						 AND YEAR(O.CreatedOn) = YEAR(GETDATE()) 
						THEN 1 ELSE 0 
					END) AS MonthlyTotalOrders
			FROM MyOrders O
			WHERE 
				O.AgencyId = @AgencyId
				AND O.PharmacyId = P.Id
				AND O.IsDeleted = 0
		) ordercalc
        WHERE JA.AgencyId = @AgencyId
          AND JA.Status = 'Pending'
		  AND JA.IsDeleted = 0
          AND P.IsDeleted = 0;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Invalid' AS Message;
        RETURN;
    END
END
GO


