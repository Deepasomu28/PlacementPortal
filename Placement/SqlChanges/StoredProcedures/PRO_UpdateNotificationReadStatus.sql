
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateNotificationReadStatus]
GO

/*
EXEC PRO_UpdateNotificationReadStatus
    @Token   = '',
    @UserId  = 23,
    @UserType = 'Pharmacy';   
*/
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateNotificationReadStatus]
(
    @Token     VARCHAR(1000) = '',
    @UserId    BIGINT        = 0,
    @UserType  VARCHAR(50)   = ''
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
    END;

    IF NOT EXISTS (
        SELECT 1 
        FROM Notification 
        WHERE IsDeleted = 0
          AND ISNULL(IsRead, 0) = 0
          AND
          (
              (UserId = @UserId AND UserType = @UserType)
              OR
              (CreatedBy = @UserId)
          )
    )
    BEGIN
        SELECT 1 AS Status, 'No notifications found to update' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Notification
        SET 
            IsRead     = 1,
            ModifiedOn = @Now,
            ModifiedBy = @UserId
        WHERE IsDeleted = 0
          AND ISNULL(IsRead, 0) = 0
          AND
          (
              (UserId = @UserId AND UserType = @UserType)

              OR
              (CreatedBy = @UserId)
          );

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'Notifications marked as read successfully' AS Message;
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
            @ErrorState,
            @ErrorSeverity,
            @ErrorLine,
            @ErrorNumber,
            @ErrorProcedure,
            @ErrorMessage,
            @UserId,      
            @Now,
            NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH;
END
GO
