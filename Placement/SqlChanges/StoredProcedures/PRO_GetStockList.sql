
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_GetStockList]	
GO
/*

EXEC PRO_GetStockList @Token = '', @SearchKey = '', @SortBy = 'BrandName', @SortOrder = 'ASC', @PageNo = 1, @PageSize = 10, @UserId = 1081;
EXEC PRO_GetStockList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"ExpiredDate": "2026-12-12"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetStockList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"Status": "Expiring Soon"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetStockList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"ExpiredDate": "2025-09-23", "Status": "Pending"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;


*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetStockList]
(
	@Token      VARCHAR(1000) = '',
	@SearchKey  VARCHAR(500) = '',
	@SortBy     VARCHAR(50) = 'Id',
	@SortOrder  VARCHAR(10) = 'DESC',
	@Filter     VARCHAR(2000) = '{}',
	@PageNo     INT = 1,
	@PageSize   INT = 10,
	@UserId     BIGINT = 0
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IsValid BIT = 0,
	  @OwnerUserId BIGINT;
	EXEC PRO_UpdateAccessToken @Token, @IsValid OUTPUT;
	
	IF (@IsValid = 0)
	BEGIN
		SELECT 0 AS Status, 'Invalid token' AS Message;
		RETURN;
	END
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
	SELECT 1 AS Status, 'Stock fetched successfully' AS Message;

	DECLARE @param NVARCHAR(1000),
			@query NVARCHAR(MAX),
			@querycore NVARCHAR(MAX),
			@rowindex VARCHAR(10)=CONVERT(VARCHAR(10),((@pageno-1)*@pagesize)+1),
			@maximumrows VARCHAR(10)=CONVERT(VARCHAR(10),@pageno*@pagesize);

   SET @Filter = ISNULL(@Filter, '{}');

    DECLARE 
        @Status      VARCHAR(50) = JSON_VALUE(@Filter, '$.Status'),
		@ExpiredDate DATE = TRY_CAST(JSON_VALUE(@Filter, '$.ExpiredDate') AS DATE);

	SET @querycore = ' 
    SELECT  
	s.Id,  
	p.BrandName,
	p.CombinationName,
	sp.CompanyName AS SupplierName,
	s.BatchNumber,
	s.UOM,
	s.Quantity,
	s.ItemQuantity,
	s.TotalQuantity,
	s.Location, 
	s.ExpiredDate,
	-- Dynamically determine expiry status
	CASE 
		WHEN s.ExpiredDate < GETDATE() THEN ''Expired''
		WHEN DATEDIFF(DAY, GETDATE(), s.ExpiredDate) <= 30 THEN ''Expiring Soon''
		ELSE ''Active''
	END AS ExpiryStatus
FROM dbo.Stock s
INNER JOIN dbo.Products p ON s.ProductId = p.Id
INNER JOIN dbo.Supplier sp ON s.SupplierId = sp.Id
WHERE s.IsDeleted = 0 
AND s.CreatedBy IN (SELECT UserId FROM #UserScope) ';

	-- SEARCH BLOCK
	SELECT @searchkey  = CONCAT('%', @searchkey, '%')
	WHERE @searchkey != '';

	SELECT @querycore = CONCAT(@querycore, 'AND (sp.CompanyName LIKE  @searchkey OR p.BrandName LIKE @searchkey 
        OR p.CombinationName LIKE @searchkey  OR s.Location LIKE  @searchkey OR s.ExpiredDate LIKE @searchkey 
		OR s.BatchNumber LIKE @SearchKey OR (p.BrandName + '' - '' + p.CombinationName) LIKE @searchkey OR s.UOM LIKE @searchkey  )' )
	WHERE @searchkey != '';

	 ----------------------------------------------------
    -- FILTER BLOCK: ExpiredDate & Status
    ----------------------------------------------------
    IF @ExpiredDate IS NOT NULL AND @Status IS NOT NULL
    BEGIN
        SET @querycore = CONCAT(@querycore, 
            ' AND CAST(s.ExpiredDate AS DATE) = ''', CONVERT(VARCHAR(10), @ExpiredDate, 120), '''',
            ' AND CASE 
                    WHEN s.ExpiredDate < GETDATE() THEN ''Expired''
                    WHEN DATEDIFF(DAY, GETDATE(), s.ExpiredDate) <= 30 THEN ''Expiring Soon''
                    ELSE ''Active''
                 END = ''', @Status, ''''
        );
    END
    ELSE IF @ExpiredDate IS NOT NULL
    BEGIN
        SET @querycore = CONCAT(@querycore, 
            ' AND CAST(s.ExpiredDate AS DATE) = ''', CONVERT(VARCHAR(10), @ExpiredDate, 120), '''');
    END
    ELSE IF @Status IS NOT NULL
    BEGIN
        SET @querycore = CONCAT(@querycore, 
            ' AND CASE 
                    WHEN s.ExpiredDate < GETDATE() THEN ''Expired''
                    WHEN DATEDIFF(DAY, GETDATE(), s.ExpiredDate) <= 30 THEN ''Expiring Soon''
                    ELSE ''Active''
                 END = ''', @Status, '''');
    END

	--- SORT BLOCK
	SELECT @sortorder = 'DESC'
	WHERE @sortorder = '';

	SELECT @sortby = 'Id'
	WHERE @sortby = '';

	SELECT @query = CONCAT( 'WITH X as (SELECT ROW_NUMBER() OVER(ORDER BY ', @sortby,' ',@sortorder ,' ) AS RowNo,*  FROM ('  , @querycore , ') A)' );

	--- PAGINATION BLOCK
	SELECT @query = CONCAT( @query,' SELECT  CASE WHEN ROW_NUMBER() OVER(ORDER BY rowno) = 1 THEN (SELECT COUNT(*) FROM x) ELSE 0 END AS TotalCount,*  FROM X' );

	SELECT @query = CONCAT(@query ,' WHERE rowno BETWEEN @rowindex  AND  @maximumrows' )
	WHERE	@pagesize != 0;

	SET @param = N'@searchkey VARCHAR(500),
                  @rowindex VARCHAR(10),
                  @maximumrows VARCHAR(10),
                  @UserId BIGINT';

    EXECUTE sp_executesql 
        @query, 
        @param, 
        @searchkey   = @searchkey, 
        @rowindex    = @rowindex,
        @maximumrows = @maximumrows,
        @UserId      = @UserId;
END
GO