
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetALLModules]
GO

/*

EXEC PRO_GetALLModules @Token = '';

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetALLModules]
(
    @Token  VARCHAR(1000) = ''
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'Modules fetched successfully' AS Message;

    SELECT 
        Id AS ModuleId,
        Name
    FROM dbo.Modules
    WHERE IsDeleted = 0 AND Status='Active';
END
GO