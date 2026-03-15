
GO
/*
-- Inventory Report for This Week
EXEC PRO_ReportPreviewData 
    @ReportType = 'MostSellingProductsReport',
    @DateRangeType = 'year',
    @FromDate = NULL,
    @ToDate = NULL;
	select * from userprofile
-- Custom Date Range for Orders Report
EXEC PRO_ReportPreviewData 
    @ReportType = 'ProductsReport',
    @DateRangeType = 'quarter',
    @FromDate = '',
    @ToDate = '',
	@UserId = 1085;


	select * from Products
	select * from Orders
	select * from Stock
*/
GO
Drop   PROCEDURE IF EXISTS [dbo].[PRO_ReportPreviewData]
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_ReportPreviewData] 
    @ReportType NVARCHAR(100),
    @DateRangeType NVARCHAR(50),  -- e.g., 'today', 'week', 'month', 'quarter', 'year', 'custom'
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
	@UserId BIGINT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @StartDate DATE,
        @EndDate DATE = CAST(GETDATE() AS DATE),
		@OwnerUserId BIGINT;
			 /* -------- OWNER IDENTIFICATION -------- */
    SELECT @OwnerUserId =
        CASE 
            WHEN CreatedBy IS NULL THEN Id
            ELSE CreatedBy
        END
    FROM UserProfile
    WHERE Id = @UserId;

    /* -------- USER SCOPE (OWNER + ALL CHILD USERS) -------- */
   CREATE TABLE #UserScope (UserId BIGINT);

INSERT INTO #UserScope VALUES (@OwnerUserId);

INSERT INTO #UserScope (UserId)
SELECT Id
FROM UserProfile
WHERE CreatedBy = @OwnerUserId;
		SELECT 1 AS Status, 'success' AS Message;

    -- Determine date range
    IF @DateRangeType = 'today'
        SET @StartDate = @EndDate;
    ELSE IF @DateRangeType = 'week'
        SET @StartDate = DATEADD(DAY, -DATEPART(WEEKDAY, GETDATE()) + 1, @EndDate);
    ELSE IF @DateRangeType = 'month'
        SET @StartDate = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
    ELSE IF @DateRangeType = 'quarter'
        SET @StartDate = DATEADD(QUARTER, DATEDIFF(QUARTER, 0, GETDATE()), 0);
    ELSE IF @DateRangeType = 'year'
        SET @StartDate = DATEFROMPARTS(YEAR(GETDATE()), 1, 1);
    ELSE IF @DateRangeType = 'custom'
    BEGIN
        SET @StartDate = ISNULL(@FromDate, '2000-01-01');
        SET @EndDate = ISNULL(@ToDate, GETDATE());
    END

	  SELECT 
        @ReportType AS ReportType,
        @DateRangeType AS DateRangeType,
        @FromDate AS InputFromDate,
        @ToDate AS InputToDate,
        FORMAT(GETDATE(), 'yyyy-MM-dd HH:mm:ss') AS GeneratedOn;

    -- INVENTORY REPORT
  IF @ReportType = 'InventoryReport'
BEGIN
    SELECT 
        CONCAT(p.BrandName, ' - ', p.CombinationName) AS ProductName,
        p.TherapeuticArea AS Category,
        s.Quantity,
        CASE 
            WHEN s.ExpiredDate < GETDATE() THEN 'Expired'
            WHEN DATEDIFF(DAY, GETDATE(), s.ExpiredDate) <= 30 THEN 'Expiring Soon'
            ELSE 'Active'
        END AS Status,
        FORMAT(s.CreatedOn, 'dd-MMM-yyyy') AS LastUpdated
    FROM Stock s
    JOIN Products p ON p.Id = s.ProductId
    WHERE s.IsDeleted = 0
      AND s.CreatedOn >= @StartDate
      AND s.CreatedOn < DATEADD(DAY, 1, @EndDate)
      AND (
            s.CreatedBy IN (SELECT UserId FROM #UserScope)
            OR s.CreatedBy IS NULL
          )
    ORDER BY s.CreatedOn DESC;
END


    -- PRODUCTS REPORT
   ELSE IF @ReportType = 'ProductsReport'
BEGIN
    SELECT 
        CONCAT(BrandName, ' - ', CombinationName) AS ProductName,
        SKU,
        TherapeuticArea,
        Status
    FROM Products
    WHERE IsDeleted = 0
      AND CreatedOn >= @StartDate
      AND CreatedOn < DATEADD(DAY, 1, @EndDate)
      AND (
            CreatedBy IN (SELECT UserId FROM #UserScope)
            OR CreatedBy IS NULL
          )
    ORDER BY CreatedOn DESC;
END


    -- ORDERS REPORT
    ELSE IF @ReportType = 'OrdersReport'
    BEGIN
        SELECT 
            Id ,
            CustomerName ,
            FORMAT(OrderDate, 'dd-MMM-yyyy') AS OrderDate,
            TotalAmount ,
            PaymentStatus 
        FROM Orders
        WHERE IsDeleted = 0 AND OrderDate BETWEEN @StartDate AND @EndDate
		AND CreatedBy IN (SELECT UserId FROM #UserScope)
        ORDER BY OrderDate DESC;
    END

    -- PRODUCT EXPIRY REPORT
  ELSE IF @ReportType = 'ProductExpiryReport'
BEGIN
    SELECT 
        CONCAT(p.BrandName, ' - ', p.CombinationName) AS ProductName,
        p.TherapeuticArea AS Category,
        s.BatchNumber,
        s.UOM,
        s.Quantity AS CurrentStock,
        s.WayOfSale,
        s.Location,
        FORMAT(s.ExpiredDate, 'dd-MMM-yyyy') AS ExpiredDate,
        CASE 
            WHEN s.ExpiredDate < GETDATE() THEN 'Expired'
            WHEN DATEDIFF(DAY, GETDATE(), s.ExpiredDate) <= 30 THEN 'Expiring Soon'
            ELSE 'Active'
        END AS Status
    FROM Stock s
    JOIN Products p ON p.Id = s.ProductId
    WHERE s.IsDeleted = 0 
      AND s.ExpiredDate BETWEEN GETDATE() AND DATEADD(DAY, 30, GETDATE())
	  AND s.CreatedBy IN (SELECT UserId FROM #UserScope)
      AND s.Quantity > 0
    ORDER BY s.ExpiredDate ASC;
END

    -- MOST SELLING PRODUCTS REPORT

    ELSE IF @ReportType = 'MostSellingProductsReport'
    BEGIN
        SELECT 
            CONCAT(p.BrandName, ' - ', p.CombinationName) AS ProductName,
            p.TherapeuticArea AS Category,
             SUM(TRY_CAST(j.Quantity AS DECIMAL(18,2))) AS UnitsSold,
			SUM(TRY_CAST(j.Quantity AS DECIMAL(18,2)) * TRY_CAST(j.Price AS DECIMAL(18,2))) AS Revenue,
            'Upward' AS Trend -- Placeholder
        FROM Orders o
        CROSS APPLY OPENJSON(o.Items)
        WITH (
            ProductId BIGINT '$.ProductId',
            Quantity DECIMAL(18,2) '$.Quantity',
            Price DECIMAL(18,2) '$.Price'
        ) j
        JOIN Products p ON p.Id = j.ProductId
        WHERE o.OrderDate BETWEEN @StartDate AND @EndDate
		AND o.CreatedBy IN (SELECT UserId FROM #UserScope)
        GROUP BY CONCAT(p.BrandName, ' - ', p.CombinationName), p.TherapeuticArea
        ORDER BY UnitsSold DESC;
    END

    ELSE IF @ReportType = 'LowSellingProductsReport'
    BEGIN
        SELECT 
            CONCAT(p.BrandName, ' - ', p.CombinationName) AS ProductName,
            p.TherapeuticArea AS Category,
            SUM(TRY_CAST(j.Quantity AS DECIMAL(18,2))) AS UnitsSold,
			SUM(TRY_CAST(j.Quantity AS DECIMAL(18,2)) * TRY_CAST(j.Price AS DECIMAL(18,2))) AS Revenue,
            'Downward' AS Trend -- Placeholder
        FROM Orders o
        CROSS APPLY OPENJSON(o.Items)
		WITH (
			ProductId BIGINT '$.ProductId',
			Quantity DECIMAL(18,2) '$.Quantity',
			Price DECIMAL(18,2) '$.Price'
		) j
        JOIN Products p ON p.Id = j.ProductId
        WHERE o.OrderDate BETWEEN @StartDate AND @EndDate
		AND o.CreatedBy IN (SELECT UserId FROM #UserScope)
        GROUP BY CONCAT(p.BrandName, ' - ', p.CombinationName), p.TherapeuticArea
        ORDER BY UnitsSold ASC;
    END

END
