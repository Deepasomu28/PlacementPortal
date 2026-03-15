
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_GetUserList]	
GO

/*

EXEC PRO_GetUserList @Token = '', @SearchKey = '', @SortBy = 'Name', @SortOrder = 'ASC',@Filter='{}', @PageNo = 1, @PageSize = 10, @UserId = 1081;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetUserList]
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

	DECLARE @IsValid BIT = 0;
	
	EXEC PRO_UpdateAccessToken @Token, @IsValid OUTPUT;
	IF (@IsValid = 0)
	BEGIN
		SELECT 0 AS Status, 'Invalid Token' AS Message;
		RETURN;
	END

	SELECT 1 AS Status, 'Users fetched successfully' AS Message;

	DECLARE @param NVARCHAR(1000),
			@query NVARCHAR(MAX),
			@querycore NVARCHAR(MAX),
			@rowindex VARCHAR(10) = CONVERT(VARCHAR(10),((@pageno-1)*@pagesize)+1),
			@maximumrows VARCHAR(10) = CONVERT(VARCHAR(10),@pageno*@pagesize);
			  SET @Filter = ISNULL(@Filter, '{}');

    DECLARE @IsActive BIT = TRY_CAST(JSON_VALUE(@Filter, '$.IsActive') AS BIT);
    DECLARE @RoleId INT = TRY_CAST(JSON_VALUE(@Filter, '$.RoleId') AS INT);

	SET @querycore = '
     SELECT 
            U.Id, 
            U.Email, 
            U.Name, 
            U.Phone,  
            R.Name AS RoleName, 
            U.IsAdmin, 
            U.IsActive, 
            U.IsLocked, 
            U.EmployeeId, 
            U.CreatedOn
        FROM dbo.UserProfile U
        LEFT JOIN dbo.Roles R ON U.RoleId = R.Id AND R.IsDeleted = 0
        WHERE U.IsDeleted = 0
		AND (U.Id = @UserId OR U.CreatedBy = @UserId)';



	-- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (U.Name LIKE  @searchkey OR U.Email LIKE @searchkey OR U.Phone LIKE @SearchKey OR U.EmployeeId LIKE @SearchKey OR R.Name LIKE @SearchKey OR U.IsActive LIKE @SearchKey )' )
	WHERE	@searchkey != '';

	---------------------------------------------------
    -- Conditional filters for RoleId and IsActive
    ---------------------------------------------------
    IF @RoleId IS NOT NULL AND @IsActive IS NOT NULL
        SET @QueryCore = CONCAT(@QueryCore, ' AND U.RoleId = ', @RoleId, ' AND U.IsActive = ', CASE WHEN @IsActive = 1 THEN '1' ELSE '0' END);
    ELSE IF @RoleId IS NOT NULL
        SET @QueryCore = CONCAT(@QueryCore, ' AND U.RoleId = ', @RoleId);
    ELSE IF @IsActive IS NOT NULL
        SET @QueryCore = CONCAT(@QueryCore, ' AND U.IsActive = ', CASE WHEN @IsActive = 1 THEN '1' ELSE '0' END);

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