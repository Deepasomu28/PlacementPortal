
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetSupplierDetail]
GO

/*

EXEC PRO_GetSupplierDetail @Token = '', @Id = 27, @UserId = 1029;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetSupplierDetail]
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

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Supplier WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT 1 AS Status, 'Supplier detail fetched successfully' AS Message;

        SELECT 
            Id,
            CompanyName,
            ContactPerson,
            Email,
            PhoneNumber,
			AlternativePhoneNumber,
            AddressLine1,
            AddressLine2,
            City,
            State,
            Country,
            ZipCode,
            PaymentType,
            Status
        FROM Supplier
        WHERE Id = @Id 
		AND IsDeleted = 0
		;
    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Supplier not found' AS Message;
    END
END
GO
