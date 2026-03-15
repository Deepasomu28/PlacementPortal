
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetNotificationList]
GO
/*

EXEC PRO_GetNotificationList 
    @Token = '', 
    @SearchKey = '', 
    @SortBy = 'Id', 
    @SortOrder = 'DESC',
    @Filter = '',
    @PageNo = 1, 
    @PageSize = 40, 
    @UserId = 1081,
    @UserType = 'Agency';   

*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetNotificationList]
(
    @Token      VARCHAR(1000) = '',
    @SearchKey  VARCHAR(500) = '',
    @SortBy     VARCHAR(50) = 'Id',
    @SortOrder  VARCHAR(10) = 'DESC',
    @Filter     VARCHAR(2000) = '',
    @PageNo     INT = 1,
    @PageSize   INT = 10,
    @UserId     BIGINT = 0,
    @UserType   VARCHAR(50) = ''      
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message; 
        RETURN;
    END

    SELECT 1 AS Status, 'Notification fetched successfully' AS Message;

    DECLARE @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize);
    DECLARE @IsAdmin BIT;


    --SELECT @IsAdmin = IsAdmin
    --FROM dbo.UserProfile
    --WHERE Id = @UserId;

    --IF (@IsAdmin = 1)
    --BEGIN
    --    UPDATE dbo.Notification
    --    SET IsRead = 1
    --    WHERE IsDeleted = 0
    --      AND (UserType = @UserType);
    --END
    --ELSE
    --BEGIN
    --    UPDATE dbo.Notification
    --    SET IsRead = 1
    --    WHERE IsDeleted = 0
    --      AND UserId = @UserId
    --      AND (UserType = @UserType);
    --END;

SET @querycore = N'
        SELECT 
            N.Id, 
            N.UserId,
            N.Title,
            N.Message,
            N.NotificationType,
            N.IsRead,
            N.CreatedOn,
            N.ReferenceId,
            N.EntityType,
            N.UserType  
        FROM dbo.Notification AS N
		LEFT JOIN Products P 
        ON P.Id = N.ReferenceId 
        AND N.EntityType = ''Product''
		LEFT JOIN Orders O 
			ON O.Id = N.ReferenceId 
			AND N.EntityType = ''Order''
		LEFT JOIN JoinAgency JA 
			ON JA.PharmacyId = N.ReferenceId 
			AND N.EntityType = ''JoinAgency''
		LEFT JOIN MyOrders MO 
			ON MO.Id = N.ReferenceId
			AND N.EntityType = ''MyOrders''
		WHERE N.IsDeleted = 0
		  AND N.IsRead = 1
		  AND
      (
          N.UserId = @UserId
		  AND N.UserType = @UserType
          OR
          (
              N.CreatedBy = @UserId
              AND N.UserType = ''Pharmacy''
          )
      )
		  AND (
				(N.EntityType = ''Product'' AND P.CreatedBy = @UserId)
			 OR (N.EntityType = ''Order'' AND O.CreatedBy = @UserId)
			 OR (N.EntityType = ''JoinAgency'')
			 OR (N.EntityType = ''MyOrders'')
		  )';


--- SEARCH BLOCK
    SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
    WHERE   @searchkey != '';

    SELECT @querycore = CONCAT(@querycore, 
        ' AND (Message LIKE  @searchkey OR NotificationType LIKE @searchkey OR Title LIKE  @searchkey )' )
    WHERE  @searchkey != '';

    --- SORT BLOCK
    SELECT @sortorder = 'DESC'
    WHERE  @sortorder  = '';

    SELECT @sortby = 'Id '
    WHERE  @sortby = '';

    SELECT @query = CONCAT(
        'WITH X as (SELECT ROW_NUMBER() OVER(ORDER BY ', 
        @sortby,' ',@sortorder ,' ) AS RowNo,*  FROM ('  , @querycore , ') A)'
    );

    --- PAGINATION BLOCK
    SELECT @query = CONCAT( 
        @query,
        ' SELECT  CASE WHEN ROW_NUMBER() OVER(ORDER BY rowno) = 1 THEN (SELECT COUNT(*) FROM x) ELSE 0 END AS TotalCount,*  FROM X' 
    );

    SELECT @query = CONCAT(@query ,' WHERE rowno BETWEEN @rowindex  AND  @maximumrows' )
    WHERE  @pagesize != 0;

SET @param = N'@searchkey VARCHAR(500),
                  @rowindex VARCHAR(10),
                  @maximumrows VARCHAR(10),
                  @UserId BIGINT,
                  @UserType VARCHAR(50)';  

    EXECUTE sp_executesql 
        @query, 
        @param,
        @searchkey = @SearchKey,
        @rowindex = @rowindex,
        @maximumrows = @maximumrows,
        @UserId = @UserId,
        @UserType = @UserType;           

END
GO
