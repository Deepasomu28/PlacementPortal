
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_ChangePassword]
GO

/*
EXEC PRO_ChangePassword
    @Token = '', 
    @AgencyId = 1081, 
    @PharmacyId = 0,
    @LoginType = 'Agency', 
    @CurrentPassword = 'Admin@12',
    @NewPassword = 'Admin@123',
    @ConfirmPassword = 'Admin@123';

	EXEC PRO_ChangePassword
    @Token = '',
    @AgencyId = 0,
    @PharmacyId = 46,
    @LoginType = 'Pharmacy',
    @CurrentPassword = 'Test@123',
    @NewPassword = 'Test@12',
    @ConfirmPassword = 'Test@12';

	EXEC PRO_ChangePassword
    @Token = '',
    @AgencyId = 0,
    @PharmacyId = 5,
    @LoginType = 'Pharmacy',
    @CurrentPassword = 'WrongPass',
    @NewPassword = 'New@12345',
    @ConfirmPassword = 'New@12345';

	EXEC PRO_ChangePassword
    @Token = '',
    @AgencyId = 0,
    @PharmacyId = 3,
    @LoginType = 'Pharmacy',
    @CurrentPassword = 'Well@123456',
    @NewPassword = 'Well@123',
    @ConfirmPassword = 'Well@123';

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_ChangePassword]
(
    @Token            VARCHAR(1000) = '',
    @AgencyId         BIGINT = 0,
    @PharmacyId       BIGINT = 0,
    @LoginType        VARCHAR(50) = '', 
    @CurrentPassword  VARCHAR(255) = '',
    @NewPassword      VARCHAR(255) = '',
    @ConfirmPassword  VARCHAR(255) = ''
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();
    DECLARE @ExistingPassword VARCHAR(255);

    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

    IF (@LoginType NOT IN ('Pharmacy', 'Agency'))
    BEGIN
        SELECT 0 AS Status, 'Invalid Login Type' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF (@LoginType = 'Agency')
        BEGIN
            SELECT @ExistingPassword = Password 
            FROM dbo.UserProfile 
            WHERE Id = @AgencyId AND IsDeleted = 0;
        END
        ELSE IF (@LoginType = 'Pharmacy')
        BEGIN
            SELECT @ExistingPassword = Password 
            FROM dbo.Pharmacy 
            WHERE Id = @PharmacyId AND IsDeleted = 0;
        END

        IF (@ExistingPassword IS NULL)
        BEGIN
            SELECT 0 AS Status, 'User not found' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF (@CurrentPassword <> '' AND @ExistingPassword <> @CurrentPassword)
        BEGIN
            SELECT 0 AS Status, 'Current password is incorrect' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF (@NewPassword = @ExistingPassword)
        BEGIN
            SELECT 0 AS Status, 'New password cannot be the same as your previous password' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF (@NewPassword <> @ConfirmPassword)
        BEGIN
            SELECT 0 AS Status, 'New password and confirm password do not match' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF (@LoginType = 'Agency')
        BEGIN
            UPDATE dbo.UserProfile
            SET 
                Password = @NewPassword,
                ModifiedBy = @AgencyId,
                ModifiedOn = @now
            WHERE Id = @AgencyId;
        END
        ELSE IF (@LoginType = 'Pharmacy')
        BEGIN
            UPDATE dbo.Pharmacy
            SET 
                Password = @NewPassword,
                ModifiedBy = @PharmacyId,
                ModifiedOn = @now
            WHERE Id = @PharmacyId;
        END;

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Password changed successfully' AS Message;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE 
            @ErrorState INT = ERROR_STATE(),
            @ErrorSeverity INT = ERROR_SEVERITY(),
            @ErrorLine INT = ERROR_LINE(),
            @ErrorNumber INT = ERROR_NUMBER(),
            @ErrorProcedure NVARCHAR(200) = ERROR_PROCEDURE(),
            @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
            @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH;
END;
GO
