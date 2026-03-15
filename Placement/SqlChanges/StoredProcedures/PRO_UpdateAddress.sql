
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateAddress]
GO

/*

-- Insert Example
EXEC PRO_UpdateAddress
    @Token = '',
    @Id = 0,
    @PharmacyId = 1,
    @AddressType = 'Home',
    @AddressLine1 = '221B Baker Street',
    @AddressLine2 = 'Marylebone',
    @City = 'London',
    @State = 'Greater London',
    @Country = 'UK',
    @ZipCode = 'NW1 6XE';


-- Update Example
	EXEC PRO_UpdateAddress
    @Token = '',
    @Id = 4,
    @PharmacyId = 1,
    @AddressType = 'Home1',
    @AddressLine1 = 'Plot No 45, Industrial Area',
    @AddressLine2 = 'Phase 2',
    @City = 'Chandigarh',
    @State = 'Chandigarh',
    @Country = 'India',
    @ZipCode = '160002';

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateAddress]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @PharmacyId   BIGINT = 0,
    @AddressType  VARCHAR(50) = '',
    @AddressLine1 VARCHAR(MAX) = '',
    @AddressLine2 VARCHAR(MAX) = NULL,
    @City         VARCHAR(200) = '',
    @State        VARCHAR(200) = '',
    @Country      VARCHAR(200) = '',
    @ZipCode      VARCHAR(200) = ''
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

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id > 0
        BEGIN
            UPDATE Address
            SET 
                AddressType  = @AddressType,
                AddressLine1 = @AddressLine1,
                AddressLine2 = @AddressLine2,
                City         = @City,
                State        = @State,
                Country      = @Country,
                ZipCode      = @ZipCode,
                ModifiedBy   = @PharmacyId,
                ModifiedOn   = @now
            WHERE Id = @Id AND PharmacyId = @PharmacyId AND IsDeleted = 0;

            SELECT 1 AS Status, 'Address updated successfully' AS Message;
        END
        ELSE
        BEGIN
            DECLARE @IsDefault BIT = 0;

            IF NOT EXISTS (SELECT 1 FROM Address WHERE PharmacyId = @PharmacyId AND IsDeleted = 0)
                SET @IsDefault = 1;

            INSERT INTO Address
                (PharmacyId, AddressType, AddressLine1, AddressLine2, City, State, Country, ZipCode, 
                 IsDefault, IsDeleted, CreatedBy, CreatedOn)
            VALUES
                (@PharmacyId, @AddressType, @AddressLine1, @AddressLine2, @City, @State, @Country, @ZipCode, 
                 @IsDefault, 0, @PharmacyId, @now);

            SELECT 1 AS Status, 'Address inserted successfully' AS Message;
        END

         COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorState INT,
                @ErrorSeverity INT,
                @ErrorLine INT,
                @ErrorNumber INT,
                @ErrorProcedure NVARCHAR(200),
                @ErrorMessage NVARCHAR(MAX);

        ROLLBACK TRANSACTION;

        SELECT  @ErrorState     = ERROR_STATE(),
                @ErrorSeverity  = ERROR_SEVERITY(),
                @ErrorLine      = ERROR_LINE(),
                @ErrorNumber    = ERROR_NUMBER(),
                @ErrorProcedure = ERROR_PROCEDURE(),
                @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO