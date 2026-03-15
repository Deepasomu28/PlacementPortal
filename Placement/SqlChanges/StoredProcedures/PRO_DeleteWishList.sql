
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_DeleteWishList]
GO

/*
EXEC PRO_DeleteWishList 
    @Token = '',
	@PharmacyId = 8,
	@ProductId =5;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_DeleteWishList]
(
    @Token      VARCHAR(1000) = '',
	@PharmacyId  BIGINT = 0,
    @ProductId    BIGINT = 0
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

   IF EXISTS (SELECT 1 FROM WishList WHERE ProductId = @ProductId AND IsDeleted = 0)

    BEGIN
        UPDATE WishList
        SET IsDeleted = 1,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PharmacyId
        WHERE ProductId=@ProductId;

        SELECT 1 AS Status, 'Wishlist item deleted successfully' AS Message;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Wishlist item not found or already deleted' AS Message;
    END
END
GO
