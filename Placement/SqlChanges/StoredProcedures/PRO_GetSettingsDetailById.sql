
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetSettingsDetailById]
GO

/*

EXEC PRO_GetSettingsDetailById @Token = '', @UserId = 1071;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetSettingsDetailById]
(
    @Token  VARCHAR(1000) = '',
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM Settings S
        INNER JOIN UserProfile UP ON UP.Id = @UserId
        WHERE 
            S.IsDeleted = 0
            AND (
                S.UserId = @UserId
                OR UP.CreatedBy = S.UserId
            )
    )
    BEGIN
        SELECT 0 AS Status, 'No record found' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'Success' AS Message;

    SELECT 
        S.Id
    FROM Settings S
    INNER JOIN UserProfile UP 
        ON UP.Id = @UserId
    WHERE 
        S.IsDeleted = 0
        AND (
            S.UserId = @UserId
            OR UP.CreatedBy = S.UserId
        );
END
GO
