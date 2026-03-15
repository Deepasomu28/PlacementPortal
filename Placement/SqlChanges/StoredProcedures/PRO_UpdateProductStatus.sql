
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateProductStatus]
GO

/*

-- Enable
EXEC PRO_UpdateProductStatus 
    @Token = '', 
    @Id = 150, 
    @Status = 'Inactive',
    @AgencyId = 1029;

-- Disable
EXEC PRO_UpdateProductStatus 
    @Token = '', 
    @Id = 150, 
    @Status = 'Active',
    @AgencyId = 1029;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateProductStatus]
(
    @Token      VARCHAR(1000) = '',
    @Id         BIGINT = 0,
    @Status     VARCHAR(50) = '',
    @AgencyId     BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Products WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Product not found' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Products
        SET 
            Status = @Status,
            ModifiedBy = @AgencyId,
            ModifiedOn = @Now
        WHERE Id = @Id AND IsDeleted = 0;

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Product status updated successfully' AS Message;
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
    END CATCH
END
GO
