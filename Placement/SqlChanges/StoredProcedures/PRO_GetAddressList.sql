
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetAddressList]
GO

/*
EXEC PRO_GetAddressList
    @Token = '',
    @PharmacyId = 24
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetAddressList]
(
    @Token        VARCHAR(1000) = '',
    @PharmacyId   BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    -- Validate token
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;

	IF NOT EXISTS (SELECT 1 FROM Pharmacy WHERE Id = @PharmacyId AND IsDeleted = 0)
        BEGIN
            SELECT 0 AS Status, 'Invalid PharmacyId' AS Message;
            RETURN;
        END;
    
	SELECT 1 AS Status, 'Success' AS Message;

        SELECT 
            Id,
            PharmacyId,
            AddressType,
            AddressLine1,
            AddressLine2,
            City,
            State,
            Country,
            ZipCode,
            IsDefault
        FROM Address 
        WHERE IsDeleted = 0 
          AND PharmacyId = @PharmacyId;
    
END
GO
