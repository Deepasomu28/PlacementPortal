
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateModule]
GO

/*

-- Insert
EXEC PRO_UpdateModule @Token = '', @Id = 0, @Name = 'Notifications', @Description = '', @Status = 'Active', @UserId = 1000;

-- Update
EXEC PRO_UpdateModule @Token = '', @Id = 1, @Name = 'Stocks', @Description = 'Stocks', @Status = 'Active', @UserId = 1001;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateModule]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @Name         VARCHAR(255) = '',
    @Description  VARCHAR(500) = '',
    @Status       VARCHAR(50) = '',
    @UserId       BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION

        IF(@Id > 0)
        BEGIN
            UPDATE  Modules
            SET     Name        = @Name,
                    Description = @Description,
                    Status      = @Status,
                    ModifiedBy  = @UserId,
                    ModifiedOn  = @now
            WHERE   Id = @Id;

            SELECT 1 AS Status, 'Module updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Modules (Name, Description, Status, CreatedBy, CreatedOn)
            VALUES (@Name, @Description, @Status, @UserId, @now);

            SELECT 1 AS Status, 'Module inserted successfully' AS Message;
        END

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        DECLARE @ErrorState INT,
                @ErrorSeverity INT,
                @ErrorLine INT,
                @ErrorNumber INT,
                @ErrorProcedure NVARCHAR(200),
                @ErrorMessage NVARCHAR(MAX);

        ROLLBACK TRANSACTION

        SELECT  @ErrorState     = ERROR_STATE(),
                @ErrorSeverity  = ERROR_SEVERITY(),
                @ErrorLine      = ERROR_LINE(),
                @ErrorNumber    = ERROR_NUMBER(),
                @ErrorProcedure = ERROR_PROCEDURE(),
                @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
