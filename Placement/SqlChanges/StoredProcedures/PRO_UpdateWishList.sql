
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateWishList]
GO

/*
-- Insert Only
EXEC PRO_UpdateWishList 
    @Token = '',
    @PharmacyId = 18,
    @ProductId = 8;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateWishList]
(
    @Token      VARCHAR(1000) = '',
	@PharmacyId  BIGINT = 0,
    @ProductId    BIGINT = 0,   
    @AddedAt    DATETIME2(7) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();
    DECLARE @AgencyId BIGINT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;
    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT @AgencyId = CreatedBy
    FROM Products
    WHERE Id = @ProductId;

    IF (@AgencyId IS NULL OR @AgencyId = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Product or Missing Agency' AS Message;
        RETURN;
    END

    IF EXISTS(
        SELECT 1 FROM WishList 
        WHERE AgencyId = @AgencyId 
          AND PharmacyId = @PharmacyId 
          AND ProductId = @ProductId 
          AND IsDeleted = 0
    )
    BEGIN
        SELECT 0 AS Status, 'Duplicate' AS Field, 'Product already in wishlist' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO WishList
            (AgencyId, PharmacyId, ProductId, AddedAt, CreatedBy, CreatedOn)
        VALUES
            (@AgencyId, @PharmacyId, @ProductId, ISNULL(@AddedAt, @now), @PharmacyId, @now);

        COMMIT TRANSACTION;

        SELECT 1 AS Status, NULL AS Field, 'Wishlist added successfully' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE @ErrorState INT = ERROR_STATE(),
                @ErrorSeverity INT = ERROR_SEVERITY(),
                @ErrorLine INT = ERROR_LINE(),
                @ErrorNumber INT = ERROR_NUMBER(),
                @ErrorProcedure NVARCHAR(200) = ERROR_PROCEDURE(),
                @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
            @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
