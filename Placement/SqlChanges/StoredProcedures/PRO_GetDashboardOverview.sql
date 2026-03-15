

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetDashboardOverview]
GO

/*
EXEC PRO_GetDashboardOverview @Token='',@UserId =1080
*/
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetDashboardOverview]
(
    @Token VARCHAR(1000) = '',
	@UserId BIGINT = 0 
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NetSalesRevenue DECIMAL(18,2) = 0,
            @Discounts DECIMAL(18,2) = 0,
            @GrossSalesRevenue DECIMAL(18,2) = 0,
            @DailySales DECIMAL(18,2) = 0,
            @MonthlySales DECIMAL(18,2) = 0,
            @YearlySales DECIMAL(18,2) = 0,
            @PendingOrderCount INT = 0,
            @LowStockProductCount INT = 0,
            @ExpiringSoonCount INT = 0,
            @IsValid BIT = 0,
			 @OwnerUserId BIGINT;
    -- Token validation
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;
    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END
	/* ---------------- OWNER IDENTIFICATION ---------------- */
    SELECT @OwnerUserId =
        CASE 
            WHEN CreatedBy IS NULL THEN Id
            ELSE CreatedBy
        END
    FROM UserProfile
    WHERE Id = @UserId;

    /* ---------------- USER SCOPE (OWNER + ALL CHILD USERS) ---------------- */
    DECLARE @UserScope TABLE (UserId BIGINT);

    -- Owner
    INSERT INTO @UserScope VALUES (@OwnerUserId);

    -- Users created by owner
    INSERT INTO @UserScope (UserId)
    SELECT Id
    FROM UserProfile
    WHERE CreatedBy = @OwnerUserId;

    -- 1️⃣ First Result: Success message
    SELECT 1 AS Status, 'Success' AS Message;

    -- Daily, Monthly, Yearly sales
    SELECT 
        @DailySales = SUM(CASE WHEN CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE) THEN TotalAmount ELSE 0 END),
        @MonthlySales = SUM(CASE WHEN MONTH(OrderDate) = MONTH(GETDATE()) AND YEAR(OrderDate) = YEAR(GETDATE()) THEN TotalAmount ELSE 0 END),
        @YearlySales = SUM(CASE WHEN YEAR(OrderDate) = YEAR(GETDATE()) THEN TotalAmount ELSE 0 END)
    FROM Orders
    WHERE PaymentStatus = 'Paid' AND IsDeleted = 0 AND  CreatedBy IN (SELECT UserId FROM @UserScope);

    -- Net Sales Revenue
    SELECT @NetSalesRevenue = SUM(TotalAmount)
    FROM Orders
    WHERE PaymentStatus = 'Paid' AND IsDeleted = 0 AND  CreatedBy IN (SELECT UserId FROM @UserScope);

    -- Discounts from JSON items
    SELECT @Discounts = SUM(Discount)
    FROM Orders
    CROSS APPLY OPENJSON(Items)
    WITH (Discount DECIMAL(18,2) '$.Discount')
    WHERE PaymentStatus = 'Paid' AND IsDeleted = 0  AND  CreatedBy IN (SELECT UserId FROM @UserScope);

    SET @Discounts = ISNULL(@Discounts, 0);
    SET @NetSalesRevenue = ISNULL(@NetSalesRevenue, 0);
    SET @GrossSalesRevenue = @NetSalesRevenue + @Discounts;

    -- Pending orders count
    SELECT @PendingOrderCount = COUNT(*)
    FROM Orders
    WHERE PaymentStatus != 'Paid' AND IsDeleted = 0  AND  CreatedBy IN (SELECT UserId FROM @UserScope);

	-- Low stock count (Batch-wise TotalQuantity)
	SELECT 
		@LowStockProductCount = COUNT(*)
	FROM
	(
		SELECT 
			s.ProductId,
			SUM(ISNULL(s.TotalQuantity, 0)) AS TotalStockQty,
			p.LowStockAlertThreshold
		FROM Stock s
		INNER JOIN Products p 
			ON p.Id = s.ProductId
		WHERE 
			s.IsDeleted = 0
			AND p.IsDeleted = 0
			AND s.CreatedBy IN (SELECT UserId FROM @UserScope)
		GROUP BY 
			s.ProductId,
			p.LowStockAlertThreshold
		HAVING 
			SUM(ISNULL(s.TotalQuantity, 0)) <= p.LowStockAlertThreshold
	) AS LowStockProducts;


    -- Expiring soon count
    SELECT @ExpiringSoonCount = COUNT(*)
    FROM Stock
    WHERE IsDeleted = 0
	  AND CreatedBy IN (SELECT UserId FROM @UserScope)
      AND ExpiredDate IS NOT NULL
      AND ExpiredDate BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(DAY, 10, CAST(GETDATE() AS DATE));

    -- 2️⃣ Second Result: All counts and sales metrics in one row
    SELECT 
        @PendingOrderCount AS PendingOrderCount,
        @LowStockProductCount AS LowStockProductCount,
        @ExpiringSoonCount AS ExpiringSoonCount,
        @GrossSalesRevenue AS GrossSalesRevenue,
        @NetSalesRevenue AS NetSalesRevenue,
        @Discounts AS Discounts,
        @DailySales AS DailySales,
        @MonthlySales AS MonthlySales,
        @YearlySales AS YearlySales;

    -- 3️⃣ Third Result: Product details
   SELECT 
        p.Id AS ProductId,
        p.BrandName,
        p.CombinationName,
        SUM(CAST(oi.Quantity AS INT)) AS TotalQuantitySold
    FROM Orders o
    CROSS APPLY OPENJSON(o.Items)
    WITH (
        ProductId DECIMAL(18,2) '$.ProductId',
        Quantity DECIMAL(18,2) '$.Quantity'
    ) AS oi
    JOIN Products p ON p.Id = CAST(oi.ProductId AS INT)
    WHERE o.IsDeleted = 0 
      AND o.PaymentStatus = 'Paid'
      AND o.CreatedBy IN (SELECT UserId FROM @UserScope)
    GROUP BY p.Id, p.BrandName, p.CombinationName
    ORDER BY TotalQuantitySold DESC;

    -- 4️⃣ Fourth Result: Order details
    SELECT TOP 3
        Id,
        DeliveryStatus
    FROM Orders
    WHERE IsDeleted = 0
	AND CreatedBy IN (SELECT UserId FROM @UserScope)
    ORDER BY OrderDate DESC;

    -- 5️⃣ Fifth Result: Sales by month
    WITH Months AS (
        SELECT 1 AS MonthNumber, 'January' AS MonthName UNION ALL
        SELECT 2, 'February' UNION ALL
        SELECT 3, 'March' UNION ALL
        SELECT 4, 'April' UNION ALL
        SELECT 5, 'May' UNION ALL
        SELECT 6, 'June' UNION ALL
        SELECT 7, 'July' UNION ALL
        SELECT 8, 'August' UNION ALL
        SELECT 9, 'September' UNION ALL
        SELECT 10, 'October' UNION ALL
        SELECT 11, 'November' UNION ALL
        SELECT 12, 'December'
    ),
    SalesByMonth AS (
        SELECT 
            MONTH(OrderDate) AS MonthNumber,
            SUM(TotalAmount) AS TotalSales
        FROM Orders
        WHERE PaymentStatus = 'Paid' AND YEAR(OrderDate) = YEAR(GETDATE())
		AND CreatedBy IN (SELECT UserId FROM @UserScope)
        GROUP BY MONTH(OrderDate)
    )
    SELECT 
        m.MonthName,
        ISNULL(s.TotalSales, 0) AS TotalSales
    FROM Months m
    LEFT JOIN SalesByMonth s ON m.MonthNumber = s.MonthNumber
    ORDER BY m.MonthNumber;
	/* 6️⃣ RESULT: LOW STOCK PRODUCT DETAILS */
    SELECT 
         MAX(s.Id) AS ProductId,
        p.BrandName,
        p.CombinationName,
        SUM(ISNULL(s.TotalQuantity, 0)) AS TotalQuantity,
        p.LowStockAlertThreshold
    FROM Stock s
    INNER JOIN Products p ON p.Id = s.ProductId
    WHERE 
        s.IsDeleted = 0
        AND p.IsDeleted = 0
        AND s.CreatedBy IN (SELECT UserId FROM @UserScope)
    GROUP BY 
        p.Id,
        p.BrandName,
        p.CombinationName,
        p.LowStockAlertThreshold
    HAVING 
        SUM(ISNULL(s.TotalQuantity, 0)) <= p.LowStockAlertThreshold
    ORDER BY TotalQuantity ASC;

END
GO
