
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdatePharmacy]
GO

/*
-- Insert Example
EXEC PRO_UpdatePharmacy 
    @Token = '',
    @PharmacyName = 'pharmacy2',
    @OwnerName = 'Pharmacy2',
    @DrugLicense = 'druglicense2.jpg',
    @ContactNumber = '9876543210',
    @Email = 'pharmacy20@yopmail.com',
    @Password = 'Test@123',
	@AddressType = 'Work',
    @AddressLine1 = 'Plot No 45, Industrial Area',
    @AddressLine2 = 'Phase 2',
    @City = 'Chandigarh',
    @State = 'Chandigarh',
    @Country = 'India',
    @ZipCode = '160002',
    @GSTNumber = 'ADC123';

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdatePharmacy]
(
    @Token          VARCHAR(1000) = '',
    @PharmacyName   VARCHAR(255) = '',
    @OwnerName      VARCHAR(255) = '',
    @DrugLicense    VARCHAR(MAX) = '',
    @ContactNumber  VARCHAR(20) = '',
    @Email          VARCHAR(100) = '',
    @Password       VARCHAR(255) = '',
	@AddressType  VARCHAR(50) = '',
    @AddressLine1 VARCHAR(MAX) = '',
    @AddressLine2 VARCHAR(MAX) = NULL,
    @City         VARCHAR(200) = '',
    @State        VARCHAR(200) = '',
    @Country      VARCHAR(200) = '',
    @ZipCode      VARCHAR(200) = '',
    @GSTNumber       VARCHAR(15) = ''
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    -- Token validation
    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;
    
    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    -- Check for duplicate email
    IF EXISTS(SELECT 1 FROM Pharmacy WHERE Email = @Email AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Email' AS Field, 'Email already exists' AS Message;
        RETURN;
    END

    BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @NewPharmacyId BIGINT;

    INSERT INTO Pharmacy 
        (PharmacyName, OwnerName, DrugLicense, ContactNumber, Email, [Password], GSTNumber, CreatedBy, CreatedOn)
    VALUES 
        (@PharmacyName, @OwnerName, @DrugLicense, @ContactNumber, @Email, @Password, @GSTNumber, 0, @now);

    SET @NewPharmacyId = SCOPE_IDENTITY();

    DECLARE @IsDefault BIT = 0;

    IF NOT EXISTS (SELECT 1 FROM Address WHERE PharmacyId = @NewPharmacyId AND IsDeleted = 0)
        SET @IsDefault = 1;

    INSERT INTO Address
        (PharmacyId, AddressType, AddressLine1, AddressLine2, City, State, Country, ZipCode, 
         IsDefault, IsDeleted, CreatedBy, CreatedOn)
    VALUES
        (@NewPharmacyId, @AddressType, @AddressLine1, @AddressLine2, @City, @State, @Country, @ZipCode, 
         @IsDefault, 0, @NewPharmacyId, @now);

    COMMIT TRANSACTION;

    SELECT 1 AS Status, NULL AS Field, 'Pharmacy inserted successfully' AS Message;

	END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE @ErrorState INT = ERROR_STATE(),
                @ErrorSeverity INT = ERROR_SEVERITY(),
                @ErrorLine INT = ERROR_LINE(),
                @ErrorNumber INT = ERROR_NUMBER(),
                @ErrorProcedure NVARCHAR(200) = ERROR_PROCEDURE(),
                @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
            @ErrorProcedure, @ErrorMessage, NULL, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
