
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetPharmacyDashboard]
GO

/*
EXEC PRO_GetPharmacyDashboard 
    @Token = '',         
    @PharmacyId = 42,
    @SearchKey = '';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetPharmacyDashboard]
(
    @Token        VARCHAR(1000) = '',
    @PharmacyId   BIGINT = 0,
    @SearchKey    NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    DECLARE 
        @ActiveAgencies INT = 0,
        @PendingRequests INT = 0,
        @PendingOrders INT = 0,
        @CompletedOrders INT = 0,
        @NotificationCount INT = 0;  

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    -- Joined agencies (approved)
    SELECT @ActiveAgencies = COUNT(*)
    FROM JoinAgency
    WHERE 
        IsDeleted = 0 
        AND Status = 'Approved'
        AND PharmacyId = @PharmacyId;

    -- Pending agency requests
    SELECT @PendingRequests = COUNT(*)
    FROM JoinAgency
    WHERE 
        IsDeleted = 0 
        AND Status = 'Pending'
        AND PharmacyId = @PharmacyId;

    -- Pending orders
    SELECT @PendingOrders = COUNT(*)
    FROM MyOrders
    WHERE 
        IsDeleted = 0
        AND PharmacyId = @PharmacyId
        AND OrderStatus IN ('Pending', 'Confirmed', 'Packed', 'OutForDelivery');

    -- Completed orders
    SELECT @CompletedOrders = COUNT(*)
    FROM MyOrders
    WHERE 
        IsDeleted = 0
        AND PharmacyId = @PharmacyId
        AND OrderStatus = 'Delivered';

    -- NOTIFICATION COUNT (UNREAD)
    SELECT 
        @NotificationCount = COUNT(1)
    FROM Notification
    WHERE 
        IsDeleted = 0
        AND IsRead = 0
        AND UserId = @PharmacyId
        AND UserType = 'Pharmacy';   

    SELECT 1 AS Status, 'Success' AS Message;

    -- Dashboard summary (now including NotificationCount)
    SELECT 
        @ActiveAgencies AS JoinedAgencies,
        @PendingRequests AS RequestedAgencies,
        @PendingOrders AS PendingOrders,
        @CompletedOrders AS DeliveredOrders,
        @NotificationCount AS NotificationCount;  

    -- Product list from joined agencies
    SELECT 
        P.Id AS ProductId,
        (P.BrandName + ' ' + P.CombinationName) AS ProductName,
        P.DosageForm AS Category,
        P.Strength,
        P.Status,
        P.ProductImage,
        P.Description,
		ST.UOM,
		ST.Quantity AS QuantityPerUnit,
        CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
        CASE WHEN W.Id IS NOT NULL THEN 1 ELSE 0 END AS WishList,
        ISNULL((SELECT COUNT(1) 
                FROM ProductReviews r2 
                WHERE r2.ProductId = P.Id 
                  AND r2.IsDeleted = 0), 0) AS TotalReviews,
        ISNULL(S.CompanyName, '') AS Manufacturer,
        ISNULL(ST.MRP,0) AS OriginalPrice,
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
        JA.AgencyId
    FROM JoinAgency JA
    INNER JOIN UserProfile UP 
        ON UP.Id = JA.AgencyId AND UP.IsDeleted = 0
    INNER JOIN Products P 
        ON P.CreatedBy = UP.Id AND P.IsDeleted = 0 AND P.Status = 'Active'
    OUTER APPLY (
        SELECT TOP 1 
            S.SupplierId,
            S.MRP,
            S.RetailPrice,
            S.Quantity,
			S.UOM
        FROM Stock S
        WHERE S.ProductId = P.Id
          AND S.IsDeleted = 0
          AND S.IsReadyToSale = 1
        ORDER BY S.Id DESC
    ) ST
    INNER JOIN Supplier S 
        ON S.Id = ST.SupplierId AND S.IsDeleted = 0
    OUTER APPLY (
        SELECT TOP 1 
            D.DiscountType,
            D.DiscountAmount
        FROM Discount D
        WHERE D.IsActive = 1 
          AND D.IsDeleted = 0
          AND GETDATE() BETWEEN D.StartDate AND D.EndDate
          AND (D.DiscountFor = 'All' OR D.DosageForm = P.DosageForm)
          AND D.CreatedBy = JA.AgencyId
        ORDER BY D.Id DESC
    ) Disc
    LEFT JOIN WishList W 
        ON W.ProductId = P.Id 
        AND W.AgencyId = JA.AgencyId
        AND W.PharmacyId = @PharmacyId 
        AND W.IsDeleted = 0
    OUTER APPLY (
        SELECT 
            AVG(CAST(r.Rating AS DECIMAL(10,2))) AS AvgRating
        FROM ProductReviews r
        WHERE r.ProductId = P.Id 
          AND r.IsDeleted = 0
    ) avgcalc
    WHERE 
        JA.PharmacyId = @PharmacyId
        AND JA.Status = 'Approved'
        AND JA.IsDeleted = 0
        AND (
            @SearchKey IS NULL OR
            P.DosageForm LIKE '%' + @SearchKey + '%'
        )
    ORDER BY P.BrandName;

	-- Pharmacy Address Details (for joined agencies)
	SELECT DISTINCT
		PharmacyId,
		AddressType,
		AddressLine1,
		AddressLine2,
		City,
		State,
		Country,
		ZipCode
	FROM Address
	Where PharmacyId = @PharmacyId
		AND IsDefault = 1
		AND IsDeleted = 0;



END
GO
