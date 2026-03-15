
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetModuleDetail]
GO

/*

EXEC PRO_GetModuleDetail @Token = '', @Id = 3, @UserId=1001;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetModuleDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT = 0,
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    
    IF EXISTS (SELECT 1 FROM Modules WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT  1   AS Status, 'Module detail fetched successfully' AS Message;

			SELECT 
            Id,
            Name,
            Description,
            Status
        FROM dbo.Modules
        WHERE Id = @Id AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Module not found' AS Message;
    END
END
GO
