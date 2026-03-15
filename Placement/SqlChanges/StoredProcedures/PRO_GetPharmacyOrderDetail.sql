
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_GetPharmacyOrderDetail]
GO

/*

EXEC PRO_GetPharmacyOrderDetail @Token = '', @OrderId = 174

*/


CREATE OR ALTER PROCEDURE [dbo].[PRO_GetPharmacyOrderDetail]
(
    @Token      VARCHAR(1000) = '',
    @OrderId    BIGINT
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

    IF NOT EXISTS (SELECT 1 FROM MyOrders WHERE Id = @OrderId AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'MyOrder not found' AS Message;
        RETURN;
    END;

    SELECT 1 AS Status, 'MyOrder detail fetched successfully' AS Message;

    ;WITH ItemData AS
    (
        SELECT 
            mop.OrderId,
            mop.ProductId,
            COALESCE(p.BrandName,'') + ' ' + COALESCE(p.CombinationName,'') + ' ' + COALESCE(p.Strength,'') AS ProductName,
            p.ProductImage,
            mop.Quantity,
            ISNULL(ST.MRP, 0) AS OriginalPrice,
            CASE 
                WHEN Disc.DiscountType = 'Percentage' 
                    THEN ROUND(ISNULL(ST.MRP,0) - (ISNULL(ST.MRP,0) * ISNULL(Disc.DiscountAmount,0) / 100.0), 2)
                WHEN Disc.DiscountType = 'INR'
                    THEN ROUND(ISNULL(ST.MRP,0) - ISNULL(Disc.DiscountAmount,0), 2)
                ELSE ISNULL(ST.RetailPrice, ISNULL(ST.MRP,0))
            END AS ActualPrice,
            ISNULL(Disc.DiscountType, 
                CASE 
                    WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
                        THEN 'Percentage'
                    ELSE NULL
                END
            ) AS DiscountType,
            CASE 
                WHEN Disc.DiscountType = 'Percentage' THEN ISNULL(Disc.DiscountAmount,0)
                WHEN Disc.DiscountType = 'INR' THEN ISNULL(Disc.DiscountAmount,0)
                ELSE 
                    CASE WHEN ISNULL(ST.MRP,0) > 0 AND ISNULL(ST.RetailPrice,0) < ISNULL(ST.MRP,0)
                        THEN ROUND(((ISNULL(ST.MRP,0) - ISNULL(ST.RetailPrice,0)) / ISNULL(ST.MRP,0)) * 100.0, 2)
                        ELSE 0 END
            END AS DiscountPercentage,
			ISNULL(pr.Rating, 0) AS Rating,
			ISNULL(pr.Comment, '') AS Comment
        FROM MyOrderProducts mop
        LEFT JOIN Products p ON p.Id = mop.ProductId
        LEFT JOIN Stock ST ON ST.ProductId = p.Id AND ST.CreatedBy = (SELECT AgencyId FROM MyOrders WHERE Id = mop.OrderId)
        OUTER APPLY (
            SELECT TOP 1 
                D.DiscountType,
                D.DiscountAmount
            FROM Discount D
            WHERE D.IsActive = 1 
              AND D.IsDeleted = 0
              AND GETDATE() BETWEEN D.StartDate AND D.EndDate
              AND (D.DiscountFor = 'All' OR D.DosageForm = p.DosageForm)
              AND D.CreatedBy = ST.CreatedBy
            ORDER BY D.Id DESC
        ) Disc
		OUTER APPLY (
			SELECT TOP 1 
				r.Rating, 
				r.Comment
			FROM ProductReviews r
			WHERE 
				r.ProductId = mop.ProductId
				AND r.IsDeleted = 0
			ORDER BY 
				r.ReviewDate DESC, r.Id DESC
		) pr
        WHERE mop.OrderId = @OrderId AND mop.IsDeleted = 0
        )
    SELECT 
        mo.Id,
        mo.OrderStatus,
		mo.PaymentStatus,
        mo.PaymentMethod,
        mo.OrderPlacedAt,
        mo.Address,
		Addr.AgencyAddress AS Agency,
        mo.DeliveredAt,
        up.Name AS AgencyName,
		ph.PharmacyName,
		ph.OwnerName,
        COUNT(i.ProductId) AS TotalItems,
        SUM(i.OriginalPrice * i.Quantity) AS Price,         
        SUM((i.OriginalPrice - i.ActualPrice) * i.Quantity) AS Discount, 
        SUM(i.ActualPrice * i.Quantity) AS TotalAmount,                 
        mo.ShippingCharge,
        (SUM(i.ActualPrice * i.Quantity) + mo.ShippingCharge) AS GrandTotal,
        (
            SELECT 
                i.ProductId,
                i.ProductName,
                i.ProductImage,
                i.Quantity,
                i.OriginalPrice,
                i.ActualPrice,
                i.DiscountType,
                i.DiscountPercentage,
                i.Rating,
                i.Comment
            FROM ItemData i
            FOR JSON PATH
        ) AS Items
    FROM MyOrders mo
    LEFT JOIN ItemData i ON i.OrderId = mo.Id
    LEFT JOIN UserProfile up ON up.Id = mo.AgencyId
	LEFT JOIN Pharmacy ph ON ph.Id = mo.PharmacyId
	OUTER APPLY
		(
			SELECT 
				CASE 
					WHEN ISNULL(S.AddressLine1, '') <> '' 
						THEN CONCAT(
							S.AddressLine1,
							CASE WHEN ISNULL(S.City, '') <> '' THEN ', ' + S.City ELSE '' END,
							CASE WHEN ISNULL(S.State, '') <> '' THEN ', ' + S.State ELSE '' END,
							CASE WHEN ISNULL(S.Country, '') <> '' THEN ', ' + S.Country ELSE '' END,
							CASE WHEN ISNULL(S.ZipCode, '') <> '' THEN ' - ' + S.ZipCode ELSE '' END
						)
					ELSE CONCAT(
							ISNULL(S.AddressLine2, ''),
							CASE WHEN ISNULL(S.City, '') <> '' THEN ', ' + S.City ELSE '' END,
							CASE WHEN ISNULL(S.State, '') <> '' THEN ', ' + S.State ELSE '' END,
							CASE WHEN ISNULL(S.Country, '') <> '' THEN ', ' + S.Country ELSE '' END,
							CASE WHEN ISNULL(S.ZipCode, '') <> '' THEN ' - ' + S.ZipCode ELSE '' END
						)
				END AS AgencyAddress
			FROM Settings S
			WHERE S.UserId = mo.AgencyId
			  AND S.IsDeleted = 0
		) Addr
    WHERE mo.Id = @OrderId AND mo.IsDeleted = 0
    GROUP BY mo.Id, mo.OrderStatus, mo.PaymentStatus, mo.PaymentMethod, mo.OrderPlacedAt, mo.Address, Addr.AgencyAddress, mo.DeliveredAt, up.Name, ph.PharmacyName, ph.OwnerName, mo.ShippingCharge;
END
GO
