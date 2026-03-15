
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetProductList]
GO

/*

EXEC PRO_GetProductList @Token = '', @SearchKey = '', @SortBy = 'BrandName', @SortOrder = 'ASC',@Filter='{}', @PageNo = 1, @PageSize = 10, @UserId = 1081;
EXEC PRO_GetProductList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter = '{"Category":"Cream/Ointment"}', @PageNo = 1, @PageSize = 10, @UserId = 1079;
EXEC PRO_GetProductList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter = '{"Status":"Active"}', @PageNo = 1, @PageSize = 10, @UserId = 1081;
EXEC PRO_GetProductList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter = '{"Status":"Active","Category":"Liquid/Syrup"}', @PageNo = 1, @PageSize = 10, @UserId = 1081;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetProductList]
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


    SELECT 1 AS Status, 'Products fetched successfully' AS Message;

    DECLARE @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize);
			 SET @Filter = ISNULL(@Filter, '{}');

    DECLARE 
        @Status VARCHAR(50) = JSON_VALUE(@Filter, '$.Status'),
        --@ProductId INT = TRY_CAST(JSON_VALUE(@Filter, '$.ProductId') AS INT);
		@Category VARCHAR(100) = JSON_VALUE(@Filter, '$.Category');

    SET @querycore = '
        SELECT Id, BrandName, CombinationName, TherapeuticArea, SKU, DosageForm, Strength, ProductImage, Status 
        FROM dbo.Products 
        WHERE IsDeleted = 0 
          AND CreatedBy IN (SELECT UserId FROM #UserScope)';
    --- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (BrandName LIKE @SearchKey OR CombinationName LIKE @SearchKey OR TherapeuticArea LIKE @SearchKey OR SKU LIKE @SearchKey OR DosageForm LIKE @SearchKey OR Strength LIKE @SearchKey OR Status LIKE @SearchKey OR (BrandName + '' - '' + CombinationName) LIKE @searchkey)' )
	WHERE	@searchkey != '';

	---------------------------------------------------
    -- Conditional filters for ProductId and Status
    ---------------------------------------------------
   IF @Status IS NOT NULL
    BEGIN
        SET @QueryCore = @QueryCore + '
            AND Status = ''' + REPLACE(@Status, '''', '''''') + '''';
    END

    IF @Category IS NOT NULL
    BEGIN
        SET @QueryCore = @QueryCore + '
            AND DosageForm = ''' + REPLACE(@Category, '''', '''''') + '''';
    END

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

	SET @param = N'
        @SearchKey  VARCHAR(500),
        @rowindex   VARCHAR(10),
        @maximumrows VARCHAR(10),
        @UserId     BIGINT';

    EXECUTE sp_executesql   
        @query, 
        @param, 
        @SearchKey  = @SearchKey, 
        @rowindex   = @rowindex,
        @maximumrows = @maximumrows,
        @UserId     = @UserId;
END
GO
