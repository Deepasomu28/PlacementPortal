
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetRoleDetail]
GO

/*
EXEC PRO_GetRoleDetail @Token = '', @Id = 35, @UserId = 1030;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetRoleDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT,
    @UserId BIGINT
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

    -- If record found --> return detail
    IF EXISTS (SELECT 1 FROM dbo.Roles WHERE Id=@Id AND IsDeleted=0 )
    BEGIN
        SELECT 1 AS Status, 'Role detail fetched successfully' AS Message;

		SELECT Id, Name, Description, Status, Permissions, ModuleId, 'Split' AS SplitData
        FROM dbo.Roles
        WHERE Id=@Id AND IsDeleted=0 ;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Role not found' AS Message;
    END
END
GO
