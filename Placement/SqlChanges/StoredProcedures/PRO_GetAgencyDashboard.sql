
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAgencyDashboard]
GO

/*
EXEC PRO_GetAgencyDashboard 
    @Token = '',         
    @AgencyId = 1081;      
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAgencyDashboard]
(
    @Token      VARCHAR(1000) = '',
    @AgencyId   BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @IsValid BIT = 0,
        @TotalPharmacies INT = 0,
        @PharmacyRequests INT = 0,
        @PendingOrders INT = 0,
        @DeliveredOrders INT = 0,
        @TotalRevenue DECIMAL(18,2) = 0,
        @MonthlyRevenue DECIMAL(18,2) = 0,
        @NotificationCount INT = 0;   

    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    -- Total pharmacies
    SELECT @TotalPharmacies = COUNT(*) 
    FROM JoinAgency 
    WHERE IsDeleted = 0 
      AND Status = 'Approved' 
      AND AgencyId = @AgencyId;

    -- Pending pharmacy requests
    SELECT @PharmacyRequests = COUNT(*) 
    FROM JoinAgency 
    WHERE IsDeleted = 0 
      AND Status = 'Pending' 
      AND AgencyId = @AgencyId;

    -- Orders & revenue
    SELECT 
        @PendingOrders = COUNT(CASE 
                                WHEN OrderStatus IN ('Pending','Confirmed','Packed','OutForDelivery') 
                                THEN 1 END),
        @DeliveredOrders = COUNT(CASE 
                                WHEN OrderStatus = 'Delivered' 
                                THEN 1 END),
        @TotalRevenue = ISNULL(SUM(TotalAmount),0),
        @MonthlyRevenue = ISNULL(SUM(
                                CASE 
                                    WHEN MONTH(OrderPlacedAt) = MONTH(GETDATE()) 
                                     AND YEAR(OrderPlacedAt) = YEAR(GETDATE()) 
                                    THEN TotalAmount 
                                    ELSE 0 
                                END
                              ),0)
    FROM MyOrders 
    WHERE IsDeleted = 0 
      AND AgencyId = @AgencyId;

    -- Unread notifications
    SELECT 
        @NotificationCount = COUNT(1)
    FROM Notification
    WHERE IsDeleted = 0
      AND IsRead = 0
      AND UserId = @AgencyId
      AND UserType = 'Agency';  


    SELECT 
        1 AS Status,
        'Success' AS Message;

    -- dashboard top summary
    SELECT
        @TotalPharmacies AS TotalPharmacies,
        @PharmacyRequests AS PharmacyRequests,
        @PendingOrders AS PendingOrders,
        @DeliveredOrders AS DeliveredOrders,
        @TotalRevenue AS TotalRevenue,
        @MonthlyRevenue AS MonthlyRevenue,
        @NotificationCount AS NotificationCount;   

    -- pharmacies joined + order stats
    SELECT 
        JA.Id AS JoinId,
        P.Id AS PharmacyId,
        P.PharmacyName,
        P.OwnerName,
        P.ContactNumber,
        P.Email,
        P.DrugLicense,
        P.IsActive,
        JA.Status AS JoinStatus,
        JA.CreatedOn AS JoinedOn,
        LTRIM(RTRIM(
            CONCAT(
                ISNULL(PA.AddressLine1, ''),
                CASE WHEN PA.AddressLine2 IS NOT NULL AND PA.AddressLine2 <> '' THEN ', ' + PA.AddressLine2 ELSE '' END,
                CASE WHEN PA.City IS NOT NULL AND PA.City <> '' THEN ', ' + PA.City ELSE '' END,
                CASE WHEN PA.State IS NOT NULL AND PA.State <> '' THEN ', ' + PA.State ELSE '' END,
                CASE WHEN PA.Country IS NOT NULL AND PA.Country <> '' THEN ', ' + PA.Country ELSE '' END,
                CASE WHEN PA.ZipCode IS NOT NULL AND PA.ZipCode <> '' THEN ' - ' + PA.ZipCode ELSE '' END
            )
        )) AS Address,
        ISNULL(ordercalc.TotalOrders, 0) AS TotalOrders,
        ISNULL(ordercalc.MonthlyTotalOrders, 0) AS MonthlyTotalOrders
    FROM JoinAgency JA
    INNER JOIN Pharmacy P 
        ON JA.PharmacyId = P.Id
    OUTER APPLY
    (
        SELECT TOP 1
            A.AddressLine1,
            A.AddressLine2,
            A.City,
            A.State,
            A.Country,
            A.ZipCode
        FROM Address A
        WHERE 
            A.PharmacyId = P.Id
            AND A.IsDeleted = 0
        ORDER BY 
            A.IsDefault DESC,
            A.Id DESC
    ) PA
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
    WHERE 
        JA.IsDeleted = 0 
        AND JA.Status = 'Approved' 
        AND JA.AgencyId = @AgencyId;

    ;WITH ProductStock AS
    (
        SELECT 
            P.Id AS ProductId,
            (P.BrandName + ' ' + P.CombinationName) AS ProductName,
            P.Status,
            S.Quantity AS TotalStock,
            P.LowStockAlertThreshold AS Threshold
        FROM Products P
        INNER JOIN Stock S 
            ON S.ProductId = P.Id 
           AND S.IsDeleted = 0
           AND S.IsReadyToSale = 1
           AND S.CreatedBy = @AgencyId
        WHERE 
            P.IsDeleted = 0
            AND P.Status = 'Active'
    )
    SELECT 
        COUNT(*) AS TotalProducts,
        COUNT(CASE WHEN Status = 'Inactive' THEN 1 END) AS DisabledProducts,
        COUNT(CASE WHEN TotalStock = 0 THEN 1 END) AS OutOfStock,
        COUNT(CASE WHEN TotalStock > 0 AND TotalStock <= Threshold THEN 1 END) AS LowStock,
        COUNT(CASE WHEN TotalStock > Threshold THEN 1 END) AS InStock
    FROM ProductStock;

-- Agency Address Details (FROM SETTINGS)
	SELECT
		S.UserId AS AgencyId,
		S.CompanyName AS AgencyName,
		S.AddressLine1,
		S.AddressLine2,
		S.City,
		S.State,
		S.Country,
		S.ZipCode
	FROM Settings S
	WHERE 
		S.UserId = @AgencyId
		AND S.IsDeleted = 0;


END
GO