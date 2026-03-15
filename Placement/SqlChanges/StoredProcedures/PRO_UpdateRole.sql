
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateRole]
GO

/*
EXEC dbo.PRO_UpdateRole 
    @Token = 'valid-token',
    @Id = 3,
    @Name = 'Admin',
    @Description = 'Full system access',
    @Status = 'Active',
    @Permissions = '[
        { "Module": "Stocks", "Add": true, "Edit": true, "Delete": true, "View": true, "Approval": true }
    ]',
    @ModuleId = '1',
    @UserId = 1001;


	select * from roles

*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateRole]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @Name         VARCHAR(255) = '',
    @Description  VARCHAR(500) = '',
    @Status       VARCHAR(50) = '',
    @Permissions  VARCHAR(MAX) = '', -- JSON string
    @ModuleId     VARCHAR(MAX) = '', -- Comma-separated values like '1,2,5'
    @UserId       BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

  

    BEGIN TRY
        BEGIN TRANSACTION;

        --  Per-user duplicate role check
        IF EXISTS (
            SELECT 1
            FROM Roles
            WHERE Name = @Name
              AND CreatedBy = @UserId
              AND IsDeleted = 0
        )
        BEGIN
            SELECT 0 AS Status, 'Role already exists for this user' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END


		IF (
			@Permissions IS NULL 
			OR LTRIM(RTRIM(@Permissions)) = '' 
			OR LTRIM(RTRIM(@Permissions)) = '[]'
		)
			BEGIN
				SELECT 0 AS Status, 'Add at least one permission' AS Message;
				ROLLBACK TRANSACTION;
				RETURN;
			END
        IF (@Id > 0)
        BEGIN
            UPDATE Roles
            SET
                Name        = @Name,
                Description = @Description,
                Status      = @Status,
                Permissions = @Permissions,
                ModuleId    = @ModuleId,
                ModifiedBy  = @UserId,
                ModifiedOn  = @now
            WHERE Id = @Id;

            SELECT 1 AS Status, 'Role updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Roles (Name, Description, Status, Permissions, ModuleId, CreatedBy, CreatedOn)
            VALUES (@Name, @Description, @Status, @Permissions, @ModuleId, @UserId, @now);

            SELECT 1 AS Status, 'Role inserted successfully' AS Message;
        END

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION

        DECLARE 
            @ErrorState     INT = ERROR_STATE(),
            @ErrorSeverity  INT = ERROR_SEVERITY(),
            @ErrorLine      INT = ERROR_LINE(),
            @ErrorNumber    INT = ERROR_NUMBER(),
            @ErrorProcedure NVARCHAR(200) = ERROR_PROCEDURE(),
            @ErrorMessage   NVARCHAR(MAX) = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, 
            @ErrorNumber, @ErrorProcedure, @ErrorMessage, 
            @UserId, @now, NULL;

        SELECT 0 AS Status, 'An error occurred' AS Message;
    END CATCH
END

