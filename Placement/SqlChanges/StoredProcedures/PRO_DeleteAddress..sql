
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_DeleteAddress]
GO

/*
EXEC PRO_DeleteAddress 
    @Token = '', 
    @Id = 1, 
    @PharmacyId = 1;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_DeleteAddress]
(
    @Token       VARCHAR(1000) = '',
    @Id          BIGINT = 0,
    @PharmacyId  BIGINT = 0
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
        SELECT 0 AS Status, 'Address not found' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Address
        SET 
            IsDeleted = 1,
            IsDefault = 0,
            ModifiedOn = @now,
            ModifiedBy = @PharmacyId
        WHERE Id = @Id AND PharmacyId = @PharmacyId AND IsDeleted = 0;

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Address deleted successfully' AS Message;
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
            @ErrorState = ERROR_STATE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorLine = ERROR_LINE(),
            @ErrorNumber = ERROR_NUMBER(),
            @ErrorProcedure = ERROR_PROCEDURE(),
            @ErrorMessage = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
             @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
             @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
