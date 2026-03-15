
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_DeleteAccount]
GO

/*
EXEC PRO_DeleteAccount 
    @Token = '', 
    @Id = 1008, 
    @LoginType = 'Agency';

	EXEC PRO_DeleteAccount 
    @Token = '', 
    @Id = 22, 
    @LoginType = 'Pharmacy';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_DeleteAccount]
(
    @Token       VARCHAR(1000) = '',
    @Id          BIGINT = 0,
    @LoginType   VARCHAR(50) = ''   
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

    IF (@LoginType NOT IN ('Pharmacy', 'Agency'))
    BEGIN
        SELECT 0 AS Status, 'Invalid LoginType. Must be Pharmacy or Agency.' AS Message;
        RETURN;
    END;

    IF (@LoginType = 'Pharmacy' AND NOT EXISTS (SELECT 1 FROM Pharmacy WHERE Id = @Id AND IsDeleted = 0))
    BEGIN
        SELECT 0 AS Status, 'Pharmacy account not found' AS Message;
        RETURN;
    END;

    IF (@LoginType = 'Agency' AND NOT EXISTS (SELECT 1 FROM UserProfile WHERE Id = @Id AND IsDeleted = 0))
    BEGIN
        SELECT 0 AS Status, 'Agency account not found' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF (@LoginType = 'Pharmacy')
        BEGIN
            UPDATE Pharmacy
            SET 
                IsDeleted = 1,
                IsActive = 0,
                ModifiedOn = @now,
                ModifiedBy = @Id
            WHERE Id = @Id AND IsDeleted = 0;
        END
        ELSE IF (@LoginType = 'Agency')
        BEGIN
            UPDATE UserProfile
            SET 
                IsDeleted = 1,
                IsActive = 0,
                ModifiedOn = @now,
                ModifiedBy = @Id
            WHERE Id = @Id AND IsDeleted = 0;
        END

        COMMIT TRANSACTION;

        SELECT 1 AS Status, ' Account deleted successfully' AS Message;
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
             @ErrorProcedure, @ErrorMessage, @Id, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
