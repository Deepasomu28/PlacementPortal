
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_DeleteUser]
GO

/*

EXEC PRO_DeleteUser @Token = '', @Id = 1003, @UserId = 1000;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_DeleteUser]
(
    @Token   VARCHAR(1000) = '',
    @Id      BIGINT = 0,
    @UserId  BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;
    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM UserProfile WHERE Id=@Id AND IsDeleted=0)
    BEGIN
        SELECT 0 AS Status, 'User not found' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION

        UPDATE UserProfile
        SET 
            IsDeleted = 1,
            ModifiedOn = @now,
            ModifiedBy = @UserId
        WHERE Id=@Id;

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'User deleted successfully' AS Message;
    END TRY
    BEGIN CATCH
        DECLARE 
            @ErrorState INT,
            @ErrorSeverity INT,
            @ErrorLine INT,
            @ErrorNumber INT,
            @ErrorProcedure NVARCHAR(200),
            @ErrorMessage NVARCHAR(MAX);

        ROLLBACK TRANSACTION;

        SELECT 
            @ErrorState=ERROR_STATE(),
            @ErrorSeverity=ERROR_SEVERITY(),
            @ErrorLine=ERROR_LINE(),
            @ErrorNumber=ERROR_NUMBER(),
            @ErrorProcedure=ERROR_PROCEDURE(),
            @ErrorMessage=ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog @ErrorState,@ErrorSeverity,@ErrorLine,@ErrorNumber,@ErrorProcedure,@ErrorMessage,@UserId,@now,NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
