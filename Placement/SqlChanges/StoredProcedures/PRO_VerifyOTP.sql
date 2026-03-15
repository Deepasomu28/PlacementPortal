GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
EXEC PRO_VerifyOTP @Token  = '',@Email = 'test1001@yopmail.com',@OTP=30367
EXEC PRO_VerifyOTP @Token  = '', @Email = 'test1003@yopmail.com', @OTP = '243620', @LoginType = 'Web'
EXEC PRO_VerifyOTP @Token  = '', @Email = 'test1006@yopmail.com', @OTP = '723283', @LoginType = 'Agency'
EXEC PRO_VerifyOTP @Token  = '', @Email = 'medplus@yopmail.com', @OTP = '565702', @LoginType = 'Pharmacy'
Select * from UserOTP
*/

CREATE OR ALTER PROCEDURE PRO_VerifyOTP
  @Token VARCHAR(1000),
    @Email VARCHAR(100),
    @OTP VARCHAR(10),
    @LoginType VARCHAR(50) = ''   -- 'Web', 'Pharmacy', 'Agency'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserId BIGINT = 0
    DECLARE @Now DATETIME2(7) = GETUTCDATE()
    DECLARE @OtpId BIGINT = 0
	DECLARE @IsValid BIT = 0
	DECLARE @DbLoginType VARCHAR(50) = ''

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
        SELECT 0 AS Status, 'Invalid login type' AS Message;
        RETURN;
    END

    -- Validate OTP
    SELECT TOP 1
        @UserId = UserId,
        @OtpId = Id
    FROM UserOTP
    WHERE Email = @Email
      AND OTP = @OTP
      AND ExpiredAt >= @Now
      AND ModifiedOn IS NULL  -- means not yet verified

    IF (@OtpId = 0 OR @UserId = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid or expired OTP' AS Message
        RETURN
    END

	-- Cross-check login type against user tables
    IF(@LoginType IN ('Web','Agency'))
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM UserProfile WHERE Id = @UserId AND Email = @Email AND IsActive = 1 AND IsDeleted = 0)
        BEGIN
            SELECT 0 AS Status, 'Invalid login type' AS Message;
            RETURN
        END
    END
    ELSE IF(@LoginType = 'Pharmacy')
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM Pharmacy WHERE Id = @UserId AND Email = @Email AND IsActive = 1 AND IsDeleted = 0)
        BEGIN
            SELECT 0 AS Status, 'Invalid login type' AS Message;
            RETURN
        END
    END


    -- Mark OTP as verified
    UPDATE UserOTP
    SET 
        ModifiedOn = @Now,
        ModifiedBy = 'User Verified'
    WHERE Id = @OtpId

    -- Return success
    SELECT 
        1 AS Status,
        'OTP verified successfully' AS Message,
        @UserId AS UserId,
        @Email AS Email,
        @LoginType AS LoginType
END
 