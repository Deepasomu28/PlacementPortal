
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateOrderStatus]
GO

/*

EXEC PRO_UpdateOrderStatus 
    @Token = '', 
    @Id = 165, 
    @OrderStatus = 'Delivered';

SELECT * FROM MyOrders WHERE Id = 165;

-- Pending, Confirmed, Packed, OutForDelivery, Delivered

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateOrderStatus]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @OrderStatus  VARCHAR(50) = '' -- Pending, Confirmed, Packed, OutForDelivery, Delivered
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();
	DECLARE @AgencyId BIGINT = 0;   
    DECLARE @PharmacyId BIGINT = 0;
    DECLARE @OrderStatusOld VARCHAR(50);
    DECLARE @PharmacyName NVARCHAR(255);
    DECLARE @AgencyName NVARCHAR(255);
    DECLARE @OrderId BIGINT;
    DECLARE @NotificationTitle NVARCHAR(255);
    DECLARE @NotificationMessage NVARCHAR(MAX);

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM MyOrders WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'MyOrders not found' AS Message;
        RETURN;
    END;

	SELECT
        @AgencyId       = AgencyId,
        @PharmacyId     = PharmacyId,
        @OrderStatusOld = OrderStatus,
        @OrderId        = Id   
    FROM MyOrders 
    WHERE Id = @Id AND IsDeleted = 0;

    BEGIN TRY
        BEGIN TRANSACTION;

	UPDATE MyOrders
	SET OrderStatus = @OrderStatus,
		ModifiedBy = @AgencyId,
		ModifiedOn = @Now
	WHERE Id = @Id AND IsDeleted = 0;

	IF (@OrderStatus = 'Delivered')
	BEGIN
		UPDATE MyOrders
		SET PaymentStatus = 'Paid'
		WHERE Id = @Id AND IsDeleted = 0;
	END

        
        SELECT @PharmacyName = PharmacyName
        FROM Pharmacy
        WHERE Id = @PharmacyId;

        SELECT @AgencyName = Name
        FROM UserProfile
        WHERE Id = @AgencyId;

        IF (@OrderStatus = 'Confirmed')
        BEGIN
            SET @NotificationTitle = 'Order Confirmed';
            SET @NotificationMessage = CONCAT(
                'Your order #', @OrderId, 
                ' with agency "', ISNULL(@AgencyName, ''), 
                '" has been confirmed.'
            );
        END
        ELSE IF (@OrderStatus = 'Packed')
        BEGIN
            SET @NotificationTitle = 'Order Packed';
            SET @NotificationMessage = CONCAT(
                'Your order #', @OrderId, 
                ' has been packed by agency "', ISNULL(@AgencyName, ''), '".'
            );
        END
        ELSE IF (@OrderStatus = 'OutForDelivery')
        BEGIN
            SET @NotificationTitle = 'Order Out For Delivery';
            SET @NotificationMessage = CONCAT(
                'Your order #', @OrderId, 
                ' is out for delivery from agency "', ISNULL(@AgencyName, ''), '".'
            );
        END
        ELSE IF (@OrderStatus = 'Delivered')
        BEGIN
            SET @NotificationTitle = 'Order Delivered';
            SET @NotificationMessage = CONCAT(
                'Your order #', @OrderId, 
                ' from agency "', ISNULL(@AgencyName, ''), 
                '" has been delivered.'
            );
        END
        ELSE
        BEGIN
            SET @NotificationTitle = 'Order Status Updated';
            SET @NotificationMessage = CONCAT(
                'The status of your order #', @OrderId, 
                ' with agency "', ISNULL(@AgencyName, ''), 
                '" has been updated to ', @OrderStatus, '.'
            );
        END;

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
        VALUES
        (
            @PharmacyId,             
            @NotificationTitle,
            @NotificationMessage,
            'OrderStatus',           
            @Id,                     
            'MyOrders',              
            'Pharmacy',              
            @AgencyId,               
            @Now
        );

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Order status updated successfully' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE 
            @ErrorState INT,
            @ErrorSeverity INT,
            @ErrorLine INT,
            @ErrorNumber INT,
            @ErrorProcedure NVARCHAR(200),
            @ErrorMessage NVARCHAR(MAX);

        SELECT  
            @ErrorState     = ERROR_STATE(),
            @ErrorSeverity  = ERROR_SEVERITY(),
            @ErrorLine      = ERROR_LINE(),
            @ErrorNumber    = ERROR_NUMBER(),
            @ErrorProcedure = ERROR_PROCEDURE(),
            @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
            @ErrorProcedure, @ErrorMessage, @AgencyId, @Now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH;
END
GO
