
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetUserDetail]
GO

/*

EXEC PRO_GetUserDetail @Token = '', @Id = 1030, @UserId = 1029;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetUserDetail]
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

    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

   IF EXISTS (
        SELECT 1
        FROM dbo.UserProfile U
        LEFT JOIN dbo.Roles R 
            ON U.RoleId = R.Id AND R.IsDeleted = 0
        WHERE U.Id = @Id 
          AND U.IsDeleted = 0  
          
    )
    BEGIN
        SELECT 1 AS Status, 'User detail fetched successfully' AS Message;

        SELECT 
		    U.Id, 
            U.Email, 
            U.Password, 
            U.Name, 
            U.Phone,
			U.RoleId,
            R.Name AS RoleName,
            U.AddressLine1, 
            U.AddressLine2, 
            U.City, 
            U.State, 
            U.Country, 
            U.ZipCode,
            U.IsAdmin, 
            U.IsActive, 
            U.IsLocked,
            U.CreatedOn, 
            U.CreatedBy, 
            U.ModifiedOn, 
            U.ModifiedBy,
            U.ProfilePic, 
            U.EmployeeId, 
            U.LastLoginDate,
            'Split' AS SplitData
        FROM dbo.UserProfile U
        LEFT JOIN dbo.Roles R 
            ON U.RoleId = R.Id AND R.IsDeleted = 0
        WHERE U.Id = @Id 
          AND U.IsDeleted = 0;  
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'User not found' AS Message;
    END
END
GO
