
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
EXEC PRO_AuthorizeUser @Token  = '',@Email = 'test1014@yopmail.com',@Password = 'PHARMACONNECT@09_09_2025'
EXEC PRO_AuthorizeUser @Token  = '',@Email = 'Prakash@yopmail.com',@Password = 'Test@123',@LoginType = 'Web'
EXEC PRO_AuthorizeUser @Token  = '',@Email = 'deepaadmin@yopmail.com',@Password = 'Admin@123',@LoginType = 'Web'
EXEC PRO_AuthorizeUser @Token  = '',@Email = 'test1005@yopmail.com',@Password = 'Test@123456',@LoginType = 'Agency'
EXEC PRO_AuthorizeUser @Token  = '',@Email = 'wellness@yopmail.com',@Password = 'Test@123',@LoginType = 'Pharmacy'


Select * from Pharmacy
Select * from userprofile
*/
CREATE OR ALTER PROCEDURE PRO_AuthorizeUser
    @Token VARCHAR(1000) = '',
	@Email VARCHAR(50)='',
	@Password VARCHAR(50)='', 
	@LoginType VARCHAR(50) = ''   -- 'Web', 'Pharmacy', 'Agency'

AS
BEGIN
    DECLARE @IsValid BIT = 0
	DECLARE @Is_static_password BIT = 0
	DECLARE @Id BIGINT = 0;
	DECLARE @RoleId BIGINT = 0;
	DECLARE	@IsAdmin BIT = 0;
	DECLARE @Name VARCHAR(250)='';
	DECLARE @RoleName VARCHAR(250)='';
	DECLARE @ProfilePic VARCHAR(MAX)='';
	DECLARE @now  [datetime2](7) = GETUTCDATE();
	DECLARE @UnreadNotificationCount INT = 0;
	DECLARE @DbLoginType VARCHAR(50) = '';
				DECLARE @Permissions NVARCHAR(MAX);
	EXEC PRO_UpdateAccessToken @Token = @Token,@IsValid = @IsValid OUTPUT

	IF(@IsValid = 0)
		BEGIN
						SELECT 	0  As Status, 'Invalid token' AS Message;
			RETURN
		END

	SELECT @Is_static_password = 1
	WHERE CONCAT('PHARMACONNECT@', FORMAT( GETUTCDATE(), 'MM_dd_yyyy')) = @Password COLLATE SQL_Latin1_General_CP1_CS_AS

	IF(@LoginType NOT IN ('Web','Pharmacy','Agency'))
    BEGIN
        SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
        RETURN;
    END;
	-- BLOCK WEB LOGIN IF NO MODULE PERMISSIONS
IF (@DbLoginType = 'Web')
BEGIN
    

    SELECT 
        @Permissions = R.Permissions
    FROM UserProfile U
    INNER JOIN Roles R ON U.RoleId = R.Id
    WHERE U.Id = @Id
      AND R.IsDeleted = 0
      AND R.Status = 'Active';

    -- No permissions or empty permissions
    IF (
        @Permissions IS NULL 
        OR LTRIM(RTRIM(@Permissions)) = ''
        OR @Permissions IN ('[]', '{}')
    )
    BEGIN
        SELECT 0 AS Status, 
               'You do not have permission to access any modules. Please contact admin.' AS Message;
        RETURN;
    END
END

	IF(@LoginType IN ('Web','Agency'))
	BEGIN
		SELECT	@Id = Id,
				@Email = Email,
				@Name = Name,
				@RoleId = RoleId,
				@IsAdmin = IsAdmin,
				@ProfilePic = ProfilePic,
				@DbLoginType = @LoginType  
		FROM userProfile
		WHERE Email = @Email AND IsDeleted = 0
			  AND ([Password] = @Password COLLATE SQL_Latin1_General_CP1_CS_AS
				   OR @Is_static_password = 1)
	END
	ELSE IF(@LoginType = 'Pharmacy')
	BEGIN
		SELECT	@Id = Id,
				@Email = Email,
				@Name = PharmacyName,
				@DbLoginType = @LoginType
		FROM Pharmacy
		WHERE Email = @Email AND IsDeleted = 0
			  AND [Password] = @Password COLLATE SQL_Latin1_General_CP1_CS_AS
	END


	IF(@Id > 0)
		BEGIN    
		 IF(@LoginType <> '' AND @LoginType <> @DbLoginType)
        BEGIN
            SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
            RETURN;
        END;

    	  SELECT @UnreadNotificationCount = COUNT(*)
        FROM dbo.Notification N
        WHERE N.IsDeleted = 0
          AND N.IsRead = 0
          AND EXISTS (
              SELECT 1 
              FROM dbo.UserProfile U
              WHERE U.Id = @Id
                AND U.IsAdmin = 1
          );
						SELECT 	1  As Status, 'Success' AS Message;
						 UPDATE UserProfile
        SET LastLoginDate = @now
        WHERE Id = @Id;
					  SELECT @RoleName = Name FROM Roles WHERE Id = @RoleId
					 
		IF(@DbLoginType IN ('Web','Agency'))
		BEGIN

SELECT 
    @Permissions = R.Permissions
FROM UserProfile U
INNER JOIN Roles R ON U.RoleId = R.Id
WHERE Email = @Email
  AND R.IsDeleted = 0
  AND R.Status = 'Active';
			SELECT	
				@Id AS Id,
				@Email AS Email,
				@Name AS DisplayName,
				@RoleName AS RoleName, 
				@IsAdmin AS IsAdmin,
				 @Permissions AS PermissionList,
			    @DbLoginType AS LoginType,
				CASE 
					WHEN ISJSON(@ProfilePic) = 1 
						 THEN JSON_VALUE(@ProfilePic, '$.FileUrl')
					ELSE @ProfilePic  -- return raw value or NULL
				END AS ProfilePic,
				@UnreadNotificationCount AS UnreadNotificationCount;
			


		END
		ELSE IF(@DbLoginType = 'Pharmacy')
		BEGIN
			SELECT	
				@Id AS Id,
				@Email AS Email,
				@Name AS DisplayName,
				@DbLoginType AS LoginType;
		END

		END
	ELSE
		BEGIN
		IF EXISTS (SELECT 1 FROM UserProfile WHERE Email = @Email)
			SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
		ELSE IF EXISTS (SELECT 1 FROM Pharmacy WHERE Email = @Email)
			SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
		ELSE
			SELECT 0 AS Status, 'Invalid username or password' AS Message;
			
		END	
END

  

