\
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_GetOrderList]	
GO
/*

EXEC PRO_GetOrderList @Token = '', @SearchKey = '', @SortBy = 'CustomerName', @SortOrder = 'ASC', @PageNo = 1, @PageSize = 10, @UserId = 1081;
EXEC PRO_GetOrderList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"OrderDate": "2025-09-23"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetOrderList @Token = '', @SearchKey = 'Verified', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"Status": "Pending"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;
EXEC PRO_GetOrderList @Token = '', @SearchKey = '', @SortBy = 'Id', @SortOrder = 'DESC',@Filter='{"OrderDate": "2025-09-23", "Status": "Pending"}', @PageNo = 1, @PageSize = 10, @UserId = 1001;

*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetOrderList]
(
	@Token      VARCHAR(1000) = '',
	@SearchKey  VARCHAR(500) = '',
	@SortBy     VARCHAR(50) = 'Id',
	@SortOrder  VARCHAR(10) = 'DESC',
	@Filter 	VARCHAR(2000) = '{}',
	@PageNo     INT = 1,
	@PageSize   INT = 10,
	@UserId     BIGINT = 0
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IsValid BIT = 0,
		  @OwnerUserId BIGINT;
	
    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;
	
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
			@rowindex VARCHAR(10)=CONVERT(VARCHAR(10),((@pageno-1)*@pagesize)+1),
			@maximumrows VARCHAR(10)=CONVERT(VARCHAR(10),@pageno*@pagesize);
			 
    SET @Filter = ISNULL(@Filter, '{}');

    DECLARE 
        @Status VARCHAR(50) = JSON_VALUE(@Filter, '$.Status'),
        @OrderDate DATE = TRY_CAST(JSON_VALUE(@Filter, '$.OrderDate') AS DATE);

		SET @querycore = '
			SELECT 
				Id,
				CustomerName,
				PhoneNumber,
				OrderDate,
				PrescriptionStatus,
				PaymentStatus,
				DeliveryStatus,
				IsConfirm,
				CASE 
					WHEN IsConfirm = 0 THEN ''Processing''
					WHEN IsConfirm = 1 THEN ''Order Confirmed''
					WHEN IsConfirm = 2 THEN ''Order Cancelled''
					ELSE ''Unknown''
				END AS ConfirmStatus
			FROM dbo.Orders 
			WHERE IsDeleted = 0 AND CreatedBy IN (SELECT UserId FROM #UserScope)
		';


	-- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, ' AND (CustomerName LIKE  @searchkey OR OrderDate LIKE @searchkey OR PrescriptionStatus LIKE @SearchKey OR PaymentStatus LIKE @SearchKey OR DeliveryStatus LIKE @SearchKey )' )
	WHERE	@searchkey != '';

	---------------------------------------------------
	-- Conditional filters for OrderDate and DeliveryStatus
	---------------------------------------------------
	IF @OrderDate IS NOT NULL AND @Status IS NOT NULL
	BEGIN
		SET @QueryCore = CONCAT(
			@QueryCore, 
			' AND CAST(OrderDate AS DATE) = ''', CONVERT(VARCHAR(10), @OrderDate, 120), '''',
			' AND DeliveryStatus = ''', @Status, ''''
		);
	END
	ELSE IF @OrderDate IS NOT NULL
	BEGIN
		SET @QueryCore = CONCAT(
			@QueryCore, 
			' AND CAST(OrderDate AS DATE) = ''', CONVERT(VARCHAR(10), @OrderDate, 120), ''''
		);
	END
	ELSE IF @Status IS NOT NULL
	BEGIN
		SET @QueryCore = CONCAT(
			@QueryCore, 
			' AND DeliveryStatus = ''', @Status, ''''
		);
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

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10),	@UserId BIGINT ';

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@UserId = @UserId 

END
GO
