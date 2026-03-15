
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateNotification]
GO


/*
EXEC [PRO_UpdateNotification] @Token='', @UserId=1080
*/
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateNotification]
(
    @Token   VARCHAR(1000) = '',
    @UserId  BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
	
    DECLARE @IsAdmin BIT = 0;
    DECLARE @IsValid BIT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    --SELECT @IsAdmin = IsAdmin 
    --FROM UserProfile 
    --WHERE Id = @UserId;

    -- Low Stock Notifications
    INSERT INTO Notification (
        UserId, 
        Title, 
        Message, 
        NotificationType, 
        ReferenceId, 
        EntityType, 
        UserType,       
        CreatedBy
    )
    SELECT 
        @UserId,
        'Low Stock Alert',
        CONCAT('Low stock: ', p.BrandName, ' - ', p.CombinationName),
        'LowStock',
        p.Id,
        'Product',
        'Agency',     
        @UserId
    FROM Stock s
    INNER JOIN Products p ON s.ProductId = p.Id
    WHERE s.Quantity <= p.LowStockAlertThreshold
      AND s.IsDeleted = 0;

    -- Expiring Stock Notifications
    INSERT INTO Notification (
        UserId, 
        Title, 
        Message, 
        NotificationType, 
        ReferenceId, 
        EntityType,
        UserType,       
        CreatedBy
    )
    SELECT 
        @UserId,
        'Stock Expiry Alert',
        CONCAT(
            'Expiring Soon: ', p.BrandName, ' - ', p.CombinationName, 
            ' (', FORMAT(s.ExpiredDate, 'yyyy-MM-dd'), ')'
        ),
        'StockExpiry',
        p.Id,
        'Product',
        'Agency',     
        @UserId
    FROM Stock s
    INNER JOIN Products p ON s.ProductId = p.Id
    WHERE s.IsDeleted = 0
      AND s.ExpiredDate IS NOT NULL
      AND s.ExpiredDate BETWEEN CAST(GETDATE() AS DATE) 
                            AND DATEADD(DAY, 10, CAST(GETDATE() AS DATE));  

    SELECT 1 AS Status, 'Notifications updated successfully' AS Message;

END
GO
