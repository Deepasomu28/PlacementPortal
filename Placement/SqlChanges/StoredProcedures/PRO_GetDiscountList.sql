
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetDiscountList]
GO

/*
EXEC PRO_GetDiscountList @Token = '', @SearchKey = '', @SortBy = 'Type', @SortOrder = 'ASC', @Filter = '{"IsActive": 1}',@PageNo = 1, @PageSize = 10, @UserId = 1081;
EXEC PRO_GetDiscountList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC', @Filter = '{"StartDate":"2025-09-01","EndDate":"2025-10-01","IsActive":1}',@PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetDiscountList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC', @Filter = '{"StartDate":"2025-10-01"}',@PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetDiscountList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC', @Filter = '{"EndDate":"2025-10-15"}',@PageNo = 1, @PageSize = 10, @UserId = 1001;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetDiscountList]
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

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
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
    SELECT 1 AS Status, 'Discounts fetched successfully' AS Message;

    DECLARE @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize)
			SET @Filter = ISNULL(@Filter, '{}');

    DECLARE 
        @StartDate DATE = TRY_CAST(JSON_VALUE(@Filter, '$.StartDate') AS DATE),
        @EndDate DATE = TRY_CAST(JSON_VALUE(@Filter, '$.EndDate') AS DATE),
        @IsActive BIT = TRY_CAST(JSON_VALUE(@Filter, '$.IsActive') AS BIT);

    SET @querycore = '
		SELECT 
		Id, 
		DiscountName,
		DiscountCode,
		DiscountType,
		Type,
		StartDate,
		EndDate,
		IsActive,
		DiscountAmount,
		DiscountFor 
		FROM dbo.Discount 
		WHERE IsDeleted = 0 AND CreatedBy IN (SELECT UserId FROM #UserScope)'

--- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (DiscountName LIKE @SearchKey OR DiscountCode LIKE @SearchKey OR DiscountType LIKE @SearchKey OR DiscountFor LIKE @SearchKey OR IsActive LIKE @SearchKey)' )
	WHERE	@searchkey != '';

	---------------------------------------------------
    -- Date Filters
    ---------------------------------------------------
    IF @StartDate IS NOT NULL
        SET @querycore = CONCAT(@querycore, ' AND StartDate >= ''', CONVERT(VARCHAR(10), @StartDate, 120), '''');

    IF @EndDate IS NOT NULL
        SET @querycore = CONCAT(@querycore, ' AND EndDate <= ''', CONVERT(VARCHAR(10), @EndDate, 120), '''');
    IF @StartDate IS NOT NULL AND @EndDate IS NOT NULL
    BEGIN
        SET @QueryCore = CONCAT(@QueryCore, 
            ' AND (StartDate >= ''', CONVERT(VARCHAR(10), @StartDate, 120), ''' 
               AND EndDate <= ''', CONVERT(VARCHAR(10), @EndDate, 120), ''')');
    END;

    IF @IsActive IS NOT NULL
        SET @QueryCore = CONCAT(@QueryCore, ' AND IsActive = ', CASE WHEN @IsActive = 1 THEN '1' ELSE '0' END);


	--- SORT BLOCK
	SELECT @sortorder = 'DESC'
	WHERE	@sortorder  ='';

	SELECT @sortby = 'Id '
	WHERE	@sortby = '';

	SELECT @query = CONCAT( 'WITH X as (SELECT ROW_NUMBER() OVER(ORDER BY ', @sortby,' ',@sortorder ,' ) AS RowNo,*  FROM ('  , @querycore , ') A)' );

	--- PAGINATION BLOCK
	SELECT @query = CONCAT( @query,' SELECT  CASE WHEN ROW_NUMBER() OVER(ORDER BY rowno) = 1 THEN (SELECT COUNT(*) FROM x) ELSE 0 END AS TotalCount,*  FROM X' );

	SELECT @query = CONCAT(@query ,' WHERE rowno BETWEEN @rowindex  AND  @maximumrows' )
	WHERE	@pagesize != 0;

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10),@UserId BIGINT ';

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@UserId = @UserId    
END
GO
