
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_UpdateAccessToken]	
GO
/*
        DECLARE @isvalid BIT = 0
EXEC PRO_UpdateAccessToken
@token = '',
@isvalid = @isvalid OUTPUT

SELECT @isvalid
*/
CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateAccessToken]
	@Token VARCHAR(1000) = '',
	@IsValid BIT = 0 OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET @IsValid = 0
	
	--DECLARE @TestToken VARCHAR(1000) = 'CXSia6PaVphqIYUL8d9VPolBwpEkBUdFKuY0BtV3ypnFnRnPIJlEw8F0qHrnU47dvQjW2ut0EZzvLFmJidhsFQ=='
	DECLARE @TestToken VARCHAR(1000) = 'sdf'
	DECLARE @IsLocal BIT = 0

	SELECT	@IsLocal = CASE WHEN COUNT(*) > 0 THEN 1 ELSE 0 END
	FROM	SiteSettings
	WHERE	SiteUrl LIKE '%localhost%'

	IF(@IsLocal = 1)
		BEGIN
			SET @IsValid = 1
			RETURN @IsValid
		END

	IF(@Token = @TestToken)
		BEGIN
			SET @IsValid = 1
		END
	ELSE IF(@Token = '')
		BEGIN
			SET @IsValid = 0
		END
	ELSE IF NOT EXISTS(SELECT NULL FROM AccessToken WHERE token = @Token)
		BEGIN
			INSERT INTO AccessToken
			(
				Token,
				CreatedOn
			)
			VALUES
			(
				@Token,
				GETDATE()
			)

			SET @IsValid = 1
		END
	
	RETURN @IsValid
END

