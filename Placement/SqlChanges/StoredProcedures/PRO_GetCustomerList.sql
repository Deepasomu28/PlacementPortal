
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_GetCustomerList]	
GO

/*

EXEC PRO_GetCustomerList 
    @Token = '', 
    @SearchKey = '', 
    @SortBy = 'CustomerName', 
    @SortOrder = 'ASC', 
    @PageNo = 1, 
    @PageSize = 10, 
    @UserId = 1081;

*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetCustomerList]
(
    @Token      VARCHAR(1000) = '',
    @SearchKey  VARCHAR(500) = '',
    @SortBy     VARCHAR(50) = 'Id',
    @SortOrder  VARCHAR(10) = 'DESC',
    @Filter     VARCHAR(2000) = '',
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
    SELECT 1 AS Status, 'Orders fetched successfully' AS Message;

    DECLARE @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@pageno - 1) * @pagesize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @pageno * @pagesize);

	SET @querycore = '
	
	SELECT Id, CustomerName, PhoneNumber, State, Country, City, AddressLine1
	FROM Orders
	WHERE IsDeleted = 0
	  AND CreatedBy IN (SELECT UserId FROM #UserScope)

		UNION ALL

		SELECT
		P.Id,
		P.PharmacyName AS CustomerName,
		P.ContactNumber AS PhoneNumber,
		A.[State],
		A.Country,
		A.City,
		A.AddressLine1
	FROM dbo.JoinAgency JA
	INNER JOIN dbo.Pharmacy P 
		ON P.Id = JA.PharmacyId
	LEFT JOIN dbo.Address A 
		ON A.PharmacyId = P.Id
	WHERE JA.IsDeleted = 0
	  AND JA.Status = ''Approved'' 
	  AND P.IsDeleted = 0
	  AND JA.AgencyId IN (SELECT UserId FROM #UserScope)
		';

-- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (CustomerName LIKE  @searchkey OR State LIKE @searchkey OR Country LIKE @SearchKey OR City LIKE @SearchKey OR PhoneNumber LIKE @SearchKey )' )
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

    SET @param = N'
        @searchkey   VARCHAR(500),
        @rowindex    VARCHAR(10),
        @maximumrows VARCHAR(10),
        @UserId      BIGINT';

    EXECUTE sp_executesql 
        @query, 
        @param, 
        @searchkey   = @searchkey, 
        @rowindex    = @rowindex,
        @maximumrows = @maximumrows,
        @UserId      = @UserId;
END
GO
