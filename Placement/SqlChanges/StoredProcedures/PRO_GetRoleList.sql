
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_GetRoleList]	
GO
/*

EXEC PRO_GetRoleList @Token = '', @SearchKey = '', @SortBy = 'Name', @SortOrder = 'ASC', @PageNo = 1, @PageSize = 10, @UserId = 1081;

*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetRoleList]
(
	@Token      VARCHAR(1000) = '',
	@SearchKey  VARCHAR(500) = '',
	@SortBy     VARCHAR(50) = 'Id',
	@SortOrder  VARCHAR(10) = 'DESC',
	@Filter 	VARCHAR(2000) = '',
	@PageNo     INT = 1,
	@PageSize   INT = 10,
	@UserId     BIGINT = 0
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IsValid BIT = 0,
	@OwnerUserId BIGINT;
	
	EXEC PRO_UpdateAccessToken @Token,@IsValid OUTPUT
	
	IF(@IsValid = 0)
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
	SELECT 1 AS Status, 'Roles fetched successfully' AS Message;

	DECLARE @param NVARCHAR(1000),
			@query NVARCHAR(MAX),
			@querycore NVARCHAR(MAX),
			@rowindex VARCHAR(10)=CONVERT(VARCHAR(10),((@pageno-1)*@pagesize)+1),
			@maximumrows VARCHAR(10)=CONVERT(VARCHAR(10),@pageno*@pagesize)

	SET @querycore=' SELECT Id, Name, Description, Status
                     FROM dbo.Roles WHERE IsDeleted=0 AND CreatedBy IN (SELECT UserId FROM #UserScope)'

	-- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (Name LIKE  @searchkey OR Status LIKE @searchkey)' )
	WHERE	@searchkey != '';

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

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10), @UserId BIGINT ';

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@UserId = @UserId
END
GO
