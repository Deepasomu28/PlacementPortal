
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_DeleteMyOrder]
GO

/*
EXEC PRO_DeleteMyOrder 
    @Token = '',
    @OrderId = 2,
    @PharmacyId = 1001;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_DeleteMyOrder]
(
    @Token      VARCHAR(1000) = '',
    @OrderId    BIGINT,
    @PharmacyId     BIGINT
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

    IF EXISTS (SELECT 1 FROM MyOrders WHERE Id = @OrderId AND IsDeleted = 0)
    BEGIN
        UPDATE MyOrders
        SET IsDeleted = 1,
            ModifiedOn = GETDATE(),
            ModifiedBy = @PharmacyId
        WHERE Id = @OrderId;

        UPDATE MyOrderProducts
        SET IsDeleted = 1,
            ModifiedOn = GETDATE(),
            ModifiedBy = @PharmacyId
        WHERE OrderId = @OrderId;

        SELECT 1 AS Status, 'Order deleted successfully' AS Message;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Order not found or already deleted' AS Message;
    END
END
GO
