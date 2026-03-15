
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_GetPharmacyOrdersList]
GO

/*
EXEC PRO_GetPharmacyOrdersList 
    @Token = '',
    @SearchKey = '',
    @SortBy = 'Id',
    @SortOrder = 'DESC',
	@Filter = 'Delivered',
    @PageNo = 1,
    @PageSize = 10,
    @AgencyId = 1029;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetPharmacyOrdersList]
(
    @Token      VARCHAR(1000) = '',
    @SearchKey  VARCHAR(500) = '',
    @SortBy     VARCHAR(50) = 'Id',
    @SortOrder  VARCHAR(10) = 'DESC',
    @Filter     VARCHAR(2000) = '',
    @PageNo     INT = 1,
    @PageSize   INT = 10,
    @AgencyId     BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME = GETDATE();
	
	EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'MyOrders fetched successfully' AS Message;

    DECLARE @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @param NVARCHAR(1000),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize);


   SET @querycore = N'
		SELECT 
			mo.Id,            
			mo.TotalAmount,
			mo.OrderStatus,
			mo.OrderPlacedAt,   
			mo.DeliveredAt,
			(
            SELECT COUNT(*) 
            FROM MyOrderProducts mop 
            WHERE mop.OrderId = mo.Id AND mop.IsDeleted = 0
        ) AS TotalItems

		FROM MyOrders mo
		WHERE mo.IsDeleted = 0 
		  AND mo.AgencyId = @AgencyId';


    --- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, 'AND (mo.OrderStatus LIKE @SearchKey )' )
	WHERE	@searchkey != '';

		-- ✅ Apply MULTIPLE Status Filter (Comma Separated)
	SELECT @querycore = CONCAT(@querycore, 
		' AND mo.OrderStatus IN (SELECT TRIM(value) FROM STRING_SPLIT(@Filter, '','')) '
	)
	WHERE ISNULL(@Filter, '') != '';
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

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10), @AgencyId BIGINT, @Filter VARCHAR(2000) ';

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@AgencyId = @AgencyId,
							@Filter = @Filter;

END
GO
