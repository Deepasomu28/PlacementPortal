
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetOrderCartList]
GO

/*
EXEC PRO_GetOrderCartList 
    @Token = '', 
    @SearchKey = '', 
    @SortBy = 'Id', 
    @SortOrder = 'DESC',
    @PageNo = 1, 
    @PageSize = 10, 
    @PharmacyId = 23;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetOrderCartList]
(
    @Token        VARCHAR(1000) = '',
    @SearchKey    VARCHAR(500) = '',
    @SortBy       VARCHAR(50) = 'Id',
    @SortOrder    VARCHAR(10) = 'DESC',
    @Filter       VARCHAR(2000) = '',
    @PageNo       INT = 1,
    @PageSize     INT = 10,
    @PharmacyId   BIGINT = 0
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
    END;

    SELECT 1 AS Status, 'Order cart fetched successfully' AS Message;

    DECLARE
            @param NVARCHAR(1000),
            @query NVARCHAR(MAX),
            @querycore NVARCHAR(MAX),
            @rowindex VARCHAR(10) = CONVERT(VARCHAR(10), ((@PageNo - 1) * @PageSize) + 1),
            @maximumrows VARCHAR(10) = CONVERT(VARCHAR(10), @PageNo * @PageSize);

	SET @querycore = N'
    SELECT 
        c.Id,
        c.PharmacyId,
        c.Currency,
        ph.PharmacyName,
        agencies.Agencies,
        summary.Summary
    FROM Cart c
    INNER JOIN Pharmacy ph 
        ON c.PharmacyId = ph.Id AND ph.IsDeleted = 0
    CROSS APPLY (
        SELECT 
            (
                SELECT 
                    ci.AgencyId,
                    up.Name AS AgencyName,
                    up.Phone AS ContactNumber,
                    up.Email AS Email,
                    (
                        SELECT 
                            ci2.Id AS CartItemId,
                            ci2.ProductId,
                            p.BrandName,
                            p.CombinationName,
                            p.ProductImage,
							p.DosageForm AS Category,
						    ISNULL(S.Manufacturer,'''') AS Manufacturer,
                            ISNULL(S.MRP,0) AS OriginalPrice,
                            CASE 
                                WHEN Disc.DiscountType = ''Percentage'' 
                                    THEN ROUND(ISNULL(S.MRP,0) - (ISNULL(S.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0), 2)
                                WHEN Disc.DiscountType = ''INR''
                                    THEN ROUND(ISNULL(S.MRP,0) - ISNULL(Disc.DiscountAmount,0), 2)
                                ELSE ISNULL(S.RetailPrice, ISNULL(S.MRP,0))
                            END AS ActualPrice,                            
							ISNULL(Disc.DiscountType, 
								CASE 
									WHEN ISNULL(S.MRP,0) > 0 AND ISNULL(S.RetailPrice,0) < ISNULL(S.MRP,0)
										THEN ''Percentage''
									ELSE NULL
								END
							) AS DiscountType,
							CASE 
								WHEN Disc.DiscountType = ''Percentage'' THEN ISNULL(Disc.DiscountAmount,0)
								WHEN Disc.DiscountType = ''INR'' THEN ISNULL(Disc.DiscountAmount,0)
								ELSE 
									CASE WHEN ISNULL(S.MRP,0) > 0 AND ISNULL(S.RetailPrice,0) < ISNULL(S.MRP,0)
										THEN ROUND(((ISNULL(S.MRP,0) - ISNULL(S.RetailPrice,0)) / ISNULL(S.MRP,0)) * 100.0, 2)
										ELSE 0 END
							END AS DiscountPercentage,
                            CAST(ISNULL(avgcalc.AvgRating,0) AS DECIMAL(10,2)) AS Rating,
                            ISNULL(avgcalc.TotalReviews,0) AS TotalReviews,
                            ISNULL(ci2.Quantity,0) AS Quantity,
                            ISNULL(ci2.TaxPercent,0) AS TaxPercent,
                            ISNULL(ci2.TaxAmount,0) AS TaxAmount,
							ISNULL(ci2.Total, 0) AS TotalWithoutTax,
							ROUND(
                            (
                                CASE 
                                    WHEN Disc.DiscountType = ''Percentage'' 
                                        THEN ISNULL(S.MRP,0) - (ISNULL(S.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0)
                                    WHEN Disc.DiscountType = ''INR''
                                        THEN ISNULL(S.MRP,0) - ISNULL(Disc.DiscountAmount,0)
                                    ELSE ISNULL(S.RetailPrice, ISNULL(S.MRP,0))
                                END
                            ) * ISNULL(ci2.Quantity,0)
                        ,2) AS Total,
                        ROUND(
                            (
                                (
                                    CASE 
                                        WHEN Disc.DiscountType = ''Percentage'' 
                                            THEN ISNULL(S.MRP,0) - (ISNULL(S.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0)
                                        WHEN Disc.DiscountType = ''INR''
                                            THEN ISNULL(S.MRP,0) - ISNULL(Disc.DiscountAmount,0)
                                        ELSE ISNULL(S.RetailPrice, ISNULL(S.MRP,0))
                                    END
                                ) * ISNULL(ci2.Quantity,0)
                            ) + ISNULL(ci2.TaxAmount,0)
                        ,2) AS TotalWithTax,        
                        CASE WHEN ISNULL(S.Quantity,0) > 0 THEN 1 ELSE 0 END AS Available
                        FROM CartItems ci2
                        INNER JOIN Products p ON ci2.ProductId = p.Id
						OUTER APPLY (
                            SELECT TOP 1 
                                ST.MRP,
                                ST.RetailPrice,
                                ST.Quantity,
                                SU.CompanyName AS Manufacturer
                            FROM Stock ST
                            INNER JOIN Supplier SU ON SU.Id = ST.SupplierId
                            WHERE ST.ProductId = p.Id
                              AND ST.IsDeleted = 0
                              AND ST.IsReadyToSale = 1
                            ORDER BY ST.Id DESC
                        ) S
                        OUTER APPLY (
                        SELECT TOP 1 
                            D.DiscountType,
                            D.DiscountAmount
                        FROM Discount D
                        WHERE 
                            D.IsActive = 1 AND D.IsDeleted = 0
                            AND GETDATE() BETWEEN D.StartDate AND D.EndDate
                            AND (D.DiscountFor = ''All'' OR D.DosageForm = p.DosageForm)
                            AND D.CreatedBy = ci.AgencyId
                        ORDER BY D.Id DESC
                    ) Disc
                        OUTER APPLY (
                        SELECT 
                            AVG(CAST(r.Rating AS DECIMAL(10,2))) AS AvgRating,
                            COUNT(1) AS TotalReviews
                        FROM ProductReviews r
                        WHERE r.ProductId = p.Id AND r.IsDeleted = 0
                    ) avgcalc
							WHERE ci2.CartId = c.Id
                          AND ci2.AgencyId = ci.AgencyId 
                          AND ci2.IsDeleted = 0
                        FOR JSON PATH
                    ) AS Items,
					 ISNULL(
                    (
                        SELECT SUM(ROUND(ISNULL(S2.MRP,0) * ISNULL(ci3.Quantity,0),2))
                        FROM CartItems ci3
                        INNER JOIN Products p2 ON ci3.ProductId = p2.Id
                        OUTER APPLY (
                            SELECT TOP 1 ST.MRP FROM Stock ST
                            WHERE ST.ProductId = p2.Id AND ST.IsDeleted = 0 AND ST.IsReadyToSale = 1
                            ORDER BY ST.Id DESC
                        ) S2
                        WHERE ci3.CartId = c.Id AND ci3.AgencyId = ci.AgencyId AND ci3.IsDeleted = 0
                    ), 0.00
                ) AS SubTotal,
                ISNULL(
                    (
                        SELECT SUM(ROUND(
                            CASE 
                                WHEN Disc2.DiscountType = ''Percentage'' THEN (ISNULL(S2.MRP,0) - (ISNULL(S2.MRP,0) * ISNULL(Disc2.DiscountAmount,0)/100.0))
                                WHEN Disc2.DiscountType = ''INR'' THEN (ISNULL(S2.MRP,0) - ISNULL(Disc2.DiscountAmount,0))
                                ELSE ISNULL(S2.RetailPrice, ISNULL(S2.MRP,0))
                            END * ISNULL(ci3.Quantity,0)
                        ,2))
                        FROM CartItems ci3
                        INNER JOIN Products p2 ON ci3.ProductId = p2.Id
                        OUTER APPLY (
                            SELECT TOP 1 ST.MRP, ST.RetailPrice FROM Stock ST
                            WHERE ST.ProductId = p2.Id AND ST.IsDeleted = 0 AND ST.IsReadyToSale = 1
                            ORDER BY ST.Id DESC
                        ) S2
                        OUTER APPLY (
                            SELECT TOP 1 D2.DiscountType, D2.DiscountAmount
                            FROM Discount D2
                            WHERE D2.IsActive = 1 AND D2.IsDeleted = 0
                                AND GETDATE() BETWEEN D2.StartDate AND D2.EndDate
                                AND (D2.DiscountFor = ''All'' OR D2.DosageForm = p2.DosageForm)
                                AND D2.CreatedBy = ci3.AgencyId
                            ORDER BY D2.Id DESC
                        ) Disc2
                        WHERE ci3.CartId = c.Id AND ci3.AgencyId = ci.AgencyId AND ci3.IsDeleted = 0
                    ), 0.00
                ) AS Total,
                ISNULL(
                    (
                        SELECT SUM(ROUND(
                            (ISNULL(S2.MRP,0) - 
                                CASE 
                                    WHEN Disc2.DiscountType = ''Percentage'' THEN (ISNULL(S2.MRP,0) - (ISNULL(S2.MRP,0) * ISNULL(Disc2.DiscountAmount,0)/100.0))
                                    WHEN Disc2.DiscountType = ''INR'' THEN (ISNULL(S2.MRP,0) - ISNULL(Disc2.DiscountAmount,0))
                                    ELSE ISNULL(S2.RetailPrice, ISNULL(S2.MRP,0))
                                END
                            ) * ISNULL(ci3.Quantity,0)
                        ,2))
                        FROM CartItems ci3
                        INNER JOIN Products p2 ON ci3.ProductId = p2.Id
                        OUTER APPLY (
                            SELECT TOP 1 ST.MRP, ST.RetailPrice FROM Stock ST
                            WHERE ST.ProductId = p2.Id AND ST.IsDeleted = 0 AND ST.IsReadyToSale = 1
                            ORDER BY ST.Id DESC
                        ) S2
                        OUTER APPLY (
                            SELECT TOP 1 D2.DiscountType, D2.DiscountAmount
                            FROM Discount D2
                            WHERE D2.IsActive = 1 AND D2.IsDeleted = 0
                                AND GETDATE() BETWEEN D2.StartDate AND D2.EndDate
                                AND (D2.DiscountFor = ''All'' OR D2.DosageForm = p2.DosageForm)
                                AND D2.CreatedBy = ci3.AgencyId
                            ORDER BY D2.Id DESC
                        ) Disc2
                        WHERE ci3.CartId = c.Id AND ci3.AgencyId = ci.AgencyId AND ci3.IsDeleted = 0
                    ), 0.00
                ) AS Discount                    
                FROM CartItems ci
                INNER JOIN UserProfile up ON ci.AgencyId = up.Id
                WHERE ci.CartId = c.Id AND ci.IsDeleted = 0
                GROUP BY ci.AgencyId, up.Name, up.Phone, up.Email
                FOR JSON PATH
            ) AS Agencies
    ) AS agencies
    CROSS APPLY (
    SELECT 
        (
            SELECT 
                SUM(ROUND(ISNULL(S2.MRP,0) * ISNULL(ci2.Quantity,0), 2)) AS SubTotal,
                ROUND(
                    SUM(ROUND(ISNULL(S2.MRP,0) * ISNULL(ci2.Quantity,0), 2)) -
                    SUM(
                        ROUND(
                            CASE 
                                WHEN Disc2.DiscountType = ''Percentage'' THEN (ISNULL(S2.MRP,0) - (ISNULL(S2.MRP,0) * ISNULL(Disc2.DiscountAmount,0)/100.0))
                                WHEN Disc2.DiscountType = ''INR'' THEN (ISNULL(S2.MRP,0) - ISNULL(Disc2.DiscountAmount,0))
                                ELSE ISNULL(S2.RetailPrice, ISNULL(S2.MRP,0))
                            END * ISNULL(ci2.Quantity,0)
                        ,2)
                    ),2
                ) AS Discount,
                SUM(ISNULL(ci2.TaxAmount, 0)) AS TaxTotal,
                ISNULL(c.DeliveryCharge, 0) AS ShippingTotal,
                ROUND(
                    SUM(
                        ROUND(
                            CASE 
                                WHEN Disc2.DiscountType = ''Percentage'' THEN (ISNULL(S2.MRP,0) - (ISNULL(S2.MRP,0) * ISNULL(Disc2.DiscountAmount,0)/100.0))
                                WHEN Disc2.DiscountType = ''INR'' THEN (ISNULL(S2.MRP,0) - ISNULL(Disc2.DiscountAmount,0))
                                ELSE ISNULL(S2.RetailPrice, ISNULL(S2.MRP,0))
                            END * ISNULL(ci2.Quantity,0)
                        ,2)
                    ) + ISNULL(c.DeliveryCharge, 0)
                ,2) AS GrandTotal,
                SUM(ci2.Quantity) AS TotalItems
            FROM CartItems ci2
            INNER JOIN Products p2 ON ci2.ProductId = p2.Id
            OUTER APPLY (
                SELECT TOP 1 ST.MRP, ST.RetailPrice 
                FROM Stock ST
                WHERE ST.ProductId = p2.Id 
                  AND ST.IsDeleted = 0 
                  AND ST.IsReadyToSale = 1
                ORDER BY ST.Id DESC
            ) S2
            OUTER APPLY (
                SELECT TOP 1 D2.DiscountType, D2.DiscountAmount
                FROM Discount D2
                WHERE D2.IsActive = 1 
                  AND D2.IsDeleted = 0
                  AND GETDATE() BETWEEN D2.StartDate AND D2.EndDate
                  AND (D2.DiscountFor = ''All'' OR D2.DosageForm = p2.DosageForm)
                  AND D2.CreatedBy = ci2.AgencyId
                ORDER BY D2.Id DESC
            ) Disc2
            WHERE ci2.CartId = c.Id 
              AND ci2.IsDeleted = 0
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
        ) AS Summary
) AS summary
    WHERE c.IsDeleted = 0 
      AND c.PharmacyId = @PharmacyId
';



      --- SEARCH BLOCK
	SELECT @searchkey  = CONCAT( '%', @searchkey, '%' )
	WHERE	@searchkey != '';

	SELECT @querycore = CONCAT(@querycore, 'AND (up.Name LIKE @SearchKey 
	OR p.BrandName LIKE @searchkey OR p.CombinationName LIKE @searchkey OR (p.BrandName + '' - '' + p.CombinationName) LIKE @searchkey 
	OR ph.PharmacyName LIKE @SearchKey OR p.DosageForm LIKE @SearchKey )' )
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

	SET @param =N'@searchkey VARCHAR(500) ,@rowindex VARCHAR(10) ,@maximumrows VARCHAR(10) ,@PharmacyId BIGINT';

	EXECUTE SP_ExecuteSql 	@query, 
							@param, 
							@searchkey = @searchkey, 
							@rowindex = @rowindex,
							@maximumrows =@maximumrows,
							@PharmacyId = @PharmacyId;

END
GO