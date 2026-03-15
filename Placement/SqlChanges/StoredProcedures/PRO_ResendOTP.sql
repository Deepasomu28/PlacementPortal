
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
EXEC PRO_ResendOTP @Token  = '',@Email = 'test1001@yopmail.com'
EXEC PRO_SendOTP @Token  = '',@Email = 'test1001@yopmail.com',@LoginType = 'Web'
EXEC PRO_SendOTP @Token  = '',@Email = 'test1005@yopmail.com',@LoginType = 'Agency'
EXEC PRO_SendOTP @Token  = '',@Email = 'wellness@yopmail.com',@LoginType = 'Pharmacy'
Select * from UserOTP
*/
CREATE OR ALTER PROCEDURE PRO_ResendOTP
    @Token VARCHAR(1000) = '',
    @Email VARCHAR(100) = '',
    @LoginType VARCHAR(50) = ''   -- 'Web', 'Pharmacy', 'Agency'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0
    DECLARE @UserId BIGINT = 0
    DECLARE @Name VARCHAR(250) = ''
    DECLARE @OTP VARCHAR(6) = ''
    DECLARE @Now DATETIME2(7) = GETUTCDATE()
    DECLARE @ExpiredAt DATETIME2(7) = DATEADD(MINUTE, 5, @Now)
	DECLARE @DbLoginType VARCHAR(50) = ''

    -- Validate token
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT

    IF (@IsValid = 0)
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

  -- Get user info based on login type
    IF(@LoginType IN ('Web','Agency'))
    BEGIN
        SELECT 
            @UserId = Id,
            @Name = Name,
            @DbLoginType = @LoginType
        FROM userProfile
        WHERE Email = @Email AND IsActive = 1 AND IsDeleted = 0
    END
    ELSE IF(@LoginType = 'Pharmacy')
    BEGIN
        SELECT 
            @UserId = Id,
            @Name = PharmacyName,
            @DbLoginType = @LoginType
        FROM Pharmacy
        WHERE Email = @Email AND IsActive = 1 AND IsDeleted = 0
    END

    -- If not found
    IF (@UserId IS NULL OR @UserId = 0)
    BEGIN
        IF EXISTS (SELECT 1 FROM UserProfile WHERE Email = @Email)
            SELECT 0 AS Status, 'Invalid login type' AS Message;
        ELSE IF EXISTS (SELECT 1 FROM Pharmacy WHERE Email = @Email)
            SELECT 0 AS Status, 'Invalid login type' AS Message;
        ELSE
            SELECT 0 AS Status, 'Email not registered' AS Message;
        RETURN
    END

    -- Optionally expire previous unused OTPs
    UPDATE UserOTP
    SET ModifiedOn = @Now,
        ModifiedBy = 'System',
        ExpiredAt = @Now  -- mark them as expired immediately
    WHERE Email = @Email AND UserId = @UserId 
      AND ExpiredAt > @Now

    -- Generate new OTP
    SELECT @OTP = RIGHT('000000' + CAST(CAST(RAND() * 1000000 AS INT) AS VARCHAR), 6)

    -- Insert new OTP
    INSERT INTO UserOTP (
        UserId,
        Email,
        OTP,
        ExpiredAt,
        CreatedOn,
        CreatedBy,
        ModifiedOn,
        ModifiedBy
    )
    VALUES (
        @UserId,
        @Email,
        @OTP,
        @ExpiredAt,
        @Now,
        'System',
        NULL,
        NULL
    )
	DECLARE @TemplateName VARCHAR(100) = 'SendOtp'

    DECLARE @Filter VARCHAR(MAX) = ''
	DECLARE @data VARCHAR(MAX) = ''

	SET @Filter = (SELECT @Email AS Email FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
	EXEC PRO_GetEmailTemplateActual 
		@EmailType = @TemplateName, 
		@Filter = @Filter, 
		@data  = @data OUTPUT
    
	-- Return response (OTP included here for testing)
    SELECT 
        1 AS Status,
        'OTP resent successfully' AS Message
         SELECT @data AS [Data]   

 			SELECT	UserName,Password,SenderName,SenderMail ,TestToMail ,SmtpClient,PortNo,IsSsl
            FROM	dbo.EmailConfiguration 
            WHERE	IsEmail = 1;

END
