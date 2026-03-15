
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_SaveCheckoutDetail];
GO

/*

-- Add/Update product
EXEC PRO_SaveCheckoutDetail
    @Token = '',
    @PharmacyId = 21,
    @PaymentMethod = 'Online',
    @AdressId = 20;
*/
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_SaveCheckoutDetail]
(
    @Token          VARCHAR(1000),
    @PharmacyId     BIGINT,
    @PaymentMethod  VARCHAR(200),
    @AdressId       BIGINT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();

    --  Validate Token
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;
    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    DECLARE @CartId BIGINT;

    --  Find Cart
    SELECT @CartId = Id 
    FROM Cart
    WHERE PharmacyId = @PharmacyId AND IsDeleted = 0;

    IF (@CartId IS NULL)
    BEGIN
        SELECT 0 AS Status, 'Cart not found' AS Message;
        RETURN;
    END;

    ----------------------------------------------------
    --  Get Selected Address
    ----------------------------------------------------
    DECLARE @FinalAddress VARCHAR(MAX);

    SELECT 
        @FinalAddress = 
            COALESCE(AddressLine1, '') + ' ' +
            COALESCE(AddressLine2, '') + ', ' +
            COALESCE(City, '') + ', ' +
            COALESCE(State, '') + ', ' +
            COALESCE(Country, '') + ' - ' +
            COALESCE(ZipCode, '')
    FROM Address
    WHERE Id = @AdressId AND PharmacyId = @PharmacyId AND IsDeleted = 0;

    IF (@FinalAddress IS NULL)
    BEGIN
        SELECT 0 AS Status, 'Invalid Address' AS Message;
        RETURN;
    END;

    ----------------------------------------------------
    --  GROUP CART BY AGENCY (ONE ORDER PER AGENCY)
    ----------------------------------------------------
;WITH AgencyWise AS
(
    SELECT  
        ci.AgencyId,
        SUM(ci.Quantity) AS TotalItems,
        SUM(ci.Total) AS SubTotal,
        SUM(ci.TaxAmount) AS TaxAmount,
        SUM(ci.TotalWithTax) AS TotalWithTax
    FROM CartItems ci
    WHERE ci.CartId = @CartId AND ci.IsDeleted = 0
    GROUP BY ci.AgencyId
)

INSERT INTO MyOrders
(
    OrderStatus, PaymentStatus, PaymentMethod,
    TotalItems, TotalAmount, DiscountAmount,
    ShippingCharge, PharmacyId, AgencyId,
    Address, OrderPlacedAt,
    OrderCartId, DiscountId
)
SELECT 
    'Pending',
    'Pending',
    @PaymentMethod,

    ag.TotalItems,
    ag.TotalWithTax + ISNULL(c.DeliveryCharge,0),
    ISNULL(c.Discount, 0),

    ISNULL(c.DeliveryCharge, 0),
    @PharmacyId,
    ag.AgencyId,

    @FinalAddress,
    GETUTCDATE(),

    @CartId,
    c.DiscountId
FROM AgencyWise ag
CROSS JOIN Cart c
WHERE c.Id = @CartId;

    ----------------------------------------------------
    --  INSERT PRODUCT DETAILS INTO MyOrderProducts
    ----------------------------------------------------
    INSERT INTO MyOrderProducts
    (
        OrderId, ProductId, Quantity,
        OriginalPrice, DiscountedPrice, DiscountType,
        Rating, CreatedOn
    )
    SELECT 
        o.Id,
        ci.ProductId,
        ci.Quantity,
        ci.Price,
        ci.Total,
        'none',
        NULL,
        GETUTCDATE()
    FROM CartItems ci
    INNER JOIN MyOrders o 
        ON o.OrderCartId = ci.CartId AND o.AgencyId = ci.AgencyId
    WHERE ci.CartId = @CartId AND ci.IsDeleted = 0;
    
	UPDATE s
    SET 
        s.ItemQuantity = CASE 
                        WHEN s.ItemQuantity >= ci.Quantity THEN s.ItemQuantity - ci.Quantity
                        ELSE 0
                     END,
        s.TotalQuantity = CASE 
                             WHEN s.TotalQuantity >= ci.Quantity THEN s.TotalQuantity - ci.Quantity
                             ELSE 0
                          END
    FROM Stock s
    INNER JOIN CartItems ci
        ON  s.ProductId  = ci.ProductId
    WHERE ci.CartId    = @CartId
      AND ci.IsDeleted = 0
      AND s.IsDeleted  = 0;


    INSERT INTO Notification
    (
        UserId,
        Title,
        Message,
        NotificationType,
        ReferenceId,
        EntityType,
        UserType,
        CreatedBy,
        CreatedOn
    )
    SELECT
        o.AgencyId AS UserId,
        'New Order Received' AS Title,
        CONCAT(
            'You have received a new order #', o.Id,
			' from pharmacy ', P.PharmacyName,
			' with ', o.TotalItems, ' item(s).'
        ) AS Message,
        'NewOrder' AS NotificationType,
        o.Id AS ReferenceId,
        'MyOrders' AS EntityType,
        'Agency' AS UserType,
        @PharmacyId AS CreatedBy,
        @Now AS CreatedOn
    FROM MyOrders o
	INNER JOIN Pharmacy P
	ON P.Id = o.PharmacyId
    WHERE o.OrderCartId = @CartId;

    ----------------------------------------------------
    --  CLEAR CART AFTER ORDER IS SAVED
    ----------------------------------------------------
    UPDATE CartItems SET IsDeleted = 1 WHERE CartId = @CartId;
    UPDATE Cart SET IsDeleted = 1 WHERE Id = @CartId;

    ----------------------------------------------------
    --  RETURN ORDER JSON
    ----------------------------------------------------
   -- First output (Status + Message)
SELECT 
    1 AS Status,
    'Order placed successfully' AS Message;

-- Second output (Orders JSON only)
SELECT 
(
    SELECT 
        o.Id AS OrderId,
        o.AgencyId,
        o.TotalItems,
        o.TotalAmount,
        o.OrderStatus,
        (
            SELECT 
                mop.ProductId,
                mop.Quantity,
                mop.OriginalPrice
            FROM MyOrderProducts mop
            WHERE mop.OrderId = o.Id AND mop.IsDeleted = 0
            FOR JSON PATH
        ) AS Items
    FROM MyOrders o
    WHERE o.OrderCartId = @CartId
    GROUP BY 
        o.Id,
        o.AgencyId,
        o.TotalItems,
        o.TotalAmount,
        o.OrderStatus
    FOR JSON PATH
) AS Orders;

END
GO