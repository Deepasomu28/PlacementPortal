

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAgencyProductList]
GO

/*
EXEC PRO_GetAgencyProductList 
    @Token = '', 
    @SearchKey = '', 
    @SortBy = 'Id', 
    @SortOrder = 'DESC',
    @Filter = '', 
    @PageNo = 1, 
    @PageSize = 10, 
    @AgencyId = 1081;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAgencyProductList]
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

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'Products fetched successfully' AS Message;

    DECLARE @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize)

    SET @querycore = '
		SELECT 
			P.Id,
			(P.BrandName + '' '' + P.CombinationName) AS ProductName,
			P.TherapeuticArea,
			P.SKU,
			P.DosageForm AS Category,
			P.Strength,
			P.ProductImage,
			P.LowStockAlertThreshold,
			CAST(ISNULL(avgcalc.AvgRating, 0) AS DECIMAL(10,2)) AS Rating,
			ISNULL(totalcalc.TotalReviews, 0) AS TotalReviews,
			MAX(CASE WHEN W.Id IS NOT NULL THEN 1 ELSE 0 END) AS WishList,
			ISNULL(ST.MRP, 0) AS OriginalPrice,
			CASE 
				WHEN Disc.DiscountType = ''Percentage'' 
					THEN ROUND(ISNULL(ST.MRP,0) - (ISNULL(ST.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0), 2)
				WHEN Disc.DiscountType = ''INR''
					THEN ROUND(ISNULL(ST.MRP,0) - ISNULL(Disc.DiscountAmount,0), 2)
				ELSE ISNULL(ST.RetailPrice, ISNULL(ST.MRP,0))
			END AS ActualPrice,
			ISNULL(Disc.DiscountType, 
				CASE 
					WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
						THEN ''Percentage''
					ELSE NULL
				END
			) AS DiscountType,
			CASE 
				WHEN Disc.DiscountType = ''Percentage'' THEN ISNULL(Disc.DiscountAmount,0)
				WHEN Disc.DiscountType = ''INR'' THEN ISNULL(Disc.DiscountAmount,0)
				ELSE 
					CASE WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
						THEN ROUND(((ISNULL(ST.MRP,0) - ISNULL(ST.RetailPrice,0)) / ISNULL(ST.MRP,0)) * 100.0, 2)
						ELSE 0 END
			END AS DiscountPercentage,
			P.Status,
			SUP.CompanyName AS Manufacturer,
			ST.ExpiredDate,
			ST.ItemQuantity AS Stock,
			ST.UOM,
			ST.IsReadyToSale,
			ST.Quantity AS QuantityPerUnit
		FROM Products P
		OUTER APPLY (
			SELECT TOP 1 
				S.SupplierId,       
				S.MRP,
				S.RetailPrice,
				S.Quantity,
				S.ExpiredDate,
				S.UOM,
				S.IsReadyToSale,
				S.ItemQuantity
			FROM Stock S
			WHERE S.ProductId = P.Id 
			  AND S.IsDeleted = 0
			ORDER BY S.ModifiedOn DESC
		) ST
		LEFT JOIN Supplier SUP ON SUP.Id = ST.SupplierId AND SUP.IsDeleted = 0
		OUTER APPLY (
			SELECT TOP 1 
				D.DiscountType,
				D.DiscountAmount
			FROM Discount D
			WHERE D.IsActive = 1 
			  AND D.IsDeleted = 0
			  AND GETDATE() BETWEEN D.StartDate AND D.EndDate
			  AND (D.DiscountFor = ''All'' OR D.DosageForm = P.DosageForm)
			  AND D.CreatedBy = @AgencyId
			ORDER BY D.Id DESC
		) Disc
		LEFT JOIN WishList W 
			ON W.ProductId = P.Id 
			AND W.AgencyId = @AgencyId 
			AND W.IsDeleted = 0
		OUTER APPLY (
			SELECT 
				AVG(CAST(R.Rating AS DECIMAL(10,2))) AS AvgRating
			FROM ProductReviews R
			WHERE R.ProductId = P.Id 
			  AND R.IsDeleted = 0
		) avgcalc
		OUTER APPLY (
			SELECT COUNT(1) AS TotalReviews
			FROM ProductReviews R2
			WHERE R2.ProductId = P.Id 
			  AND R2.IsDeleted = 0
		) totalcalc
		WHERE P.IsDeleted = 0
		  AND P.CreatedBy = @AgencyId
		GROUP BY 
			P.Id,
			P.BrandName,
			P.CombinationName,
			P.TherapeuticArea,
			P.SKU,
			P.DosageForm,
			P.Strength,
			P.ProductImage,
			P.LowStockAlertThreshold,
			avgcalc.AvgRating,
			totalcalc.TotalReviews,
			ST.MRP,
			ST.RetailPrice,
			Disc.DiscountType,
			Disc.DiscountAmount,
			P.Status,
			SUP.CompanyName,
			ST.ExpiredDate,
			ST.Quantity,
			ST.ItemQuantity,
			ST.UOM,
			ST.IsReadyToSale
		';

    --- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, 'AND (P.BrandName LIKE @SearchKey OR P.CombinationName LIKE @SearchKey OR P.TherapeuticArea LIKE @SearchKey OR P.SKU LIKE @SearchKey OR P.DosageForm LIKE @SearchKey OR P.Strength LIKE @SearchKey OR P.Status LIKE @SearchKey OR (P.BrandName + '' - '' + P.CombinationName) LIKE @searchkey)' )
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

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10), @AgencyId BIGINT'; 

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@AgencyId = @AgencyId;

END
GO
