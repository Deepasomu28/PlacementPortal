
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
EXEC PRO_ResetPassword @Token  = '',@Email = 'deepaadmin@yopmail.com',@NewPassword="Admin@1234",@LoginType='Agency'
EXEC PRO_ResetPassword @Token  = '', @Email = 'test1001@yopmail.com', @NewPassword='Test@123', @LoginType='Web'
EXEC PRO_ResetPassword @Token  = '', @Email = 'ajaysingh@gmail.com', @NewPassword='Ajay@12345', @LoginType='Pharmacy'
Select * from UserProfile
*/
CREATE OR ALTER PROCEDURE PRO_ResetPassword
    @Token VARCHAR(1000),
    @Email VARCHAR(100),
    @NewPassword VARCHAR(100),
    @LoginType VARCHAR(50) = ''   -- 'Web', 'Pharmacy', 'Agency'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0
    DECLARE @UserId BIGINT = 0
	DECLARE @OldPassword VARCHAR(100)
    DECLARE @Now DATETIME2(7) = GETUTCDATE()

    -- Validate token
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT

    IF @IsValid = 0
    BEGIN
        SELECT 0 AS Status, 'Invalid token' AS Message
        RETURN
    END

      -- Validate login type
    IF(@LoginType NOT IN ('Web','Pharmacy','Agency'))
    BEGIN
        SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message
        RETURN
    END
	
    -- Identify user by login type
    IF(@LoginType IN ('Web','Agency'))
    BEGIN
        SELECT @UserId = Id,
		  @OldPassword = [Password]
        FROM UserProfile
        WHERE Email = @Email AND IsActive = 1 AND IsDeleted = 0
    END
    ELSE IF(@LoginType = 'Pharmacy')
    BEGIN
        SELECT @UserId = Id,
		  @OldPassword = [Password]
        FROM Pharmacy
        WHERE Email = @Email AND IsActive = 1 AND IsDeleted = 0
    END

    IF (@UserId IS NULL OR @UserId = 0)
    BEGIN
        SELECT 0 AS Status, 'User not found or inactive' AS Message
        RETURN
    END
	 /*-------------------------------
      4. Prevent same password reuse
    --------------------------------*/
    IF (@OldPassword = @NewPassword)
    BEGIN
        SELECT 
            0 AS Status,
            'Try another password. New password cannot be same as old password' AS Message;
        RETURN;
    END
    -- Update password
    IF(@LoginType IN ('Web','Agency'))
    BEGIN
        UPDATE UserProfile
        SET [Password] = @NewPassword
        WHERE Id = @UserId
    END
    ELSE IF(@LoginType = 'Pharmacy')
    BEGIN
        UPDATE Pharmacy
        SET [Password] = @NewPassword
        WHERE Id = @UserId
    END

    -- Final response
    SELECT 
        1 AS Status,
        'Password updated successfully' AS Message
END
