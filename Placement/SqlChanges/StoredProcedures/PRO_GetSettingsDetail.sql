
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetSettingsDetail]
GO

/*
EXEC PRO_GetSettingsDetail @Token = '', @Id = 8, @UserId = 1070;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetSettingsDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT = 0,
    @UserId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @IsValid BIT = 0;
    
    EXEC PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;
    
    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF EXISTS (
        SELECT 1 
        FROM Settings 
        WHERE Id = @Id 
          AND UserId = @UserId 
          AND IsDeleted = 0
    )
    BEGIN
        SELECT 1 AS Status, 'Settings detail fetched successfully' AS Message;

        SELECT 
            Id,
            CompanyName,
            ContactPersonName,
            ContactEmail,
            ContactNo,
            SupportEmail,
            SupportContactNo,
            Logo,
            AddressLine1,
            AddressLine2,
            City,
            State,
            Country,
            ZipCode,
            Rating, 
            IsJoined,
            LicenseImage, 
            LicenseNumber,
            GSTNumber,
            CurrencyType,
            UserId,
            'Split' AS SplitData
        FROM Settings
        WHERE Id = @Id 
          AND UserId = @UserId
          AND IsDeleted = 0;
    END
    ELSE IF EXISTS (
        SELECT 1
        FROM Settings S
        INNER JOIN UserProfile UP
            ON UP.CreatedBy = S.UserId
        WHERE 
          UP.Id = @UserId
          AND S.IsDeleted = 0
    )
    BEGIN
        SELECT 1 AS Status, 'Settings detail fetched successfully' AS Message;

        SELECT 
            S.Id,
            S.CompanyName,
            S.ContactPersonName,
            S.ContactEmail,
            S.ContactNo,
            S.SupportEmail,
            S.SupportContactNo,
            S.Logo,
            S.AddressLine1,
            S.AddressLine2,
            S.City,
            S.State,
            S.Country,
            S.ZipCode,
            S.Rating, 
            S.IsJoined,
            S.LicenseImage, 
            S.LicenseNumber,
            S.GSTNumber,
            S.CurrencyType,
            S.UserId,
            'Split' AS SplitData
        FROM Settings S
        INNER JOIN UserProfile UP 
            ON UP.CreatedBy = S.UserId
        WHERE 
          UP.Id = @UserId
          AND S.IsDeleted = 0;
    END

    ELSE
    BEGIN
        SELECT 0 AS Status, 'Settings not found or access denied' AS Message;
    END
END
GO
