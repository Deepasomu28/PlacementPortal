
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetALLRoles]
GO

/*

EXEC PRO_GetALLRoles @Token = '', @UserId = 1080;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetALLRoles]
(
    @Token  VARCHAR(1000) = '',
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @OwnerUserId BIGINT;

    /* -------- TOKEN VALIDATION -------- */
    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    /* -------- OWNER IDENTIFICATION -------- */
    SELECT 
        @OwnerUserId =
            CASE 
                WHEN CreatedBy IS NULL THEN Id
                ELSE CreatedBy
            END
    FROM UserProfile
    WHERE Id = @UserId
      AND IsDeleted = 0;

    IF (@OwnerUserId IS NULL)
    BEGIN
        SELECT 0 AS Status, 'Invalid User' AS Message;
        RETURN;
    END

    /* -------- USER HIERARCHY -------- */
    DECLARE @UserList TABLE (Id BIGINT PRIMARY KEY);

    -- Insert owner
    INSERT INTO @UserList (Id)
    VALUES (@OwnerUserId);

    DECLARE @RowsInserted INT = 1;

    WHILE (@RowsInserted > 0)
    BEGIN
        INSERT INTO @UserList (Id)
        SELECT U.Id
        FROM UserProfile U
        INNER JOIN @UserList UL ON U.CreatedBy = UL.Id
        WHERE U.IsDeleted = 0
          AND NOT EXISTS (
                SELECT 1 
                FROM @UserList X 
                WHERE X.Id = U.Id
          );

        SET @RowsInserted = @@ROWCOUNT;
    END

    /* -------- SUCCESS MESSAGE -------- */
    SELECT 1 AS Status, 'Roles fetched successfully' AS Message;

    /* -------- FETCH ROLES -------- */
  SELECT
    R.Id   AS RoleId,
    R.Name
FROM Roles R
WHERE R.IsDeleted = 0
  AND R.Status = 'Active'
  AND (
        R.Id = 1
        OR R.CreatedBy IN (SELECT Id FROM @UserList)
      )
ORDER BY 
    CASE WHEN R.Id = 1 THEN 0 ELSE 1 END,
    R.Name;

END
GO


GO
