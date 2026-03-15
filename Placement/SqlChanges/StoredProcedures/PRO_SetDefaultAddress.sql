
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_SetDefaultAddress]
GO

/*
EXEC PRO_SetDefaultAddress
    @Token = '',
    @Id = 2,
    @PharmacyId = 1
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_SetDefaultAddress]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @PharmacyId   BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM Address WHERE Id = @Id AND PharmacyId = @PharmacyId AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Address' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Address
        SET IsDefault = 0
        WHERE PharmacyId = @PharmacyId AND IsDeleted = 0;

        UPDATE Address
        SET 
            IsDefault = 1,
            ModifiedBy = @PharmacyId,
            ModifiedOn = @now
        WHERE Id = @Id AND PharmacyId = @PharmacyId AND IsDeleted = 0;

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Default address updated successfully.' AS Message;
        RETURN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 0 AS Status, 'Invalid' AS Message;
        RETURN;
    END CATCH
END
GO
