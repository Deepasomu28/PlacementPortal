
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_GetProfileDetail]
GO

/*
EXEC PRO_GetProfileDetail @Token = '', @Id = 1081, @LoginType = 'Agency';
EXEC PRO_GetProfileDetail @Token = '', @Id = 53,   @LoginType = 'Pharmacy';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetProfileDetail]
(
    @Token      VARCHAR(1000) = '',
    @Id         BIGINT = 0,
    @LoginType  VARCHAR(50) = ''   -- 'Pharmacy', 'Agency'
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

    IF(@LoginType NOT IN ('Pharmacy','Agency'))
    BEGIN
        SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
        RETURN;
    END

    IF(@LoginType = 'Agency')
     BEGIN
        IF EXISTS (
            SELECT 1 FROM dbo.UserProfile UP
            WHERE UP.Id = @Id AND UP.IsDeleted = 0
        )
        BEGIN
            SELECT 1 AS Status, 'Profile fetched successfully' AS Message;

            SELECT 
                UP.Id,
                UP.Name,
                UP.Email,
                UP.Phone AS ContactNumber,
				UP.ProfilePic,
                'Agency' AS LoginType,
                S.CompanyName,
                S.ContactPersonName,
                S.SupportEmail,
                S.SupportContactNo,
                S.Logo,
                S.LicenseImage,
                S.LicenseNumber
            FROM dbo.UserProfile UP
            LEFT JOIN dbo.Settings S
                ON S.UserId = UP.Id
               AND S.IsDeleted = 0
            WHERE UP.Id = @Id 
              AND UP.IsDeleted = 0;       
        END
        ELSE
        BEGIN
            SELECT 0 AS Status, 'Agency not found' AS Message;
        END
    END
    ELSE IF(@LoginType = 'Pharmacy')
    BEGIN
        IF EXISTS (
            SELECT 1 FROM dbo.Pharmacy P
            WHERE P.Id = @Id AND P.IsDeleted = 0
        )
        BEGIN
            SELECT 1 AS Status, 'Profile fetched successfully' AS Message;

            SELECT 
                P.Id,
                P.PharmacyName,
                P.OwnerName,
                P.ContactNumber,
                P.Email,
				P.ProfileImage,
			    P.GSTNumber,
				P.DrugLicense,
				p.Logo,
                'Pharmacy' AS LoginType
            FROM dbo.Pharmacy P
            WHERE P.Id = @Id AND P.IsDeleted = 0;
        END
        ELSE
        BEGIN
            SELECT 0 AS Status, 'Pharmacy not found' AS Message;
        END
    END
END
GO