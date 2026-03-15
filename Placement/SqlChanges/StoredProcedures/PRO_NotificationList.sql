
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_NotificationList]
GO

/*

EXEC PRO_NotificationList 
    @Token = '', 
    @SearchKey = '', 
    @SortBy = 'Title', 
    @SortOrder = 'ASC',
    @Filter = '',
    @PageNo = 1, 
    @PageSize = 30, 
    @UserId = 1081,
    @UserType = 'Agency';
	
	select * from Notification;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_NotificationList]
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
         WHERE N.IsDeleted = 0
          AND N.UserId = @UserId
          AND N.UserType = @UserType';


    SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
    WHERE   @searchkey != '';

    SELECT @querycore = CONCAT(@querycore, 
        ' AND (Message LIKE  @searchkey OR NotificationType LIKE @searchkey OR Title LIKE  @searchkey )' )
    WHERE  @searchkey != '';


    SELECT @sortorder = 'DESC'
    WHERE  @sortorder  = '';

    SELECT @sortby = 'Id '
    WHERE  @sortby = '';

    SELECT @query = CONCAT(
        'WITH X as (SELECT ROW_NUMBER() OVER(ORDER BY ', 
        @sortby,' ',@sortorder ,' ) AS RowNo,*  FROM ('  , @querycore , ') A)'
    );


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
