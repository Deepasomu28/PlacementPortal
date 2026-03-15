
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateSupplier]
GO

/*

--insert
EXEC PRO_UpdateSupplier 
    @Token = '',
    @Id = 0,
    @CompanyName = 'ABC Pharma Ltd',
    @ContactPerson = 'John Doe',
    @Email = 'john@abcpharma.com',
    @PhoneNumber = '9876543210',
	@AlternativePhoneNumber = '9876543210',
    @AddressLine1 = '123 Pharma Street',
    @AddressLine2 = 'Building B',
    @City = 'Hyderabad',
    @State = 'Telangana',
    @Country = 'India',
    @ZipCode = '500001',
    @PaymentType = 'Cash',
    @Status = 'Active',
    @UserId = 1001;

--update
EXEC PRO_UpdateSupplier 
    @Token = '',
    @Id = 4,
    @CompanyName = 'ABC Pharma Pvt Ltd',
    @ContactPerson = 'Jane Doe',
    @Email = 'jane@abcpharma.com',
    @PhoneNumber = '9876543210',
	@AlternativePhoneNumber = '9876543210',
    @AddressLine1 = '123 Pharma Street',
    @AddressLine2 = 'Block A',
    @City = 'Hyderabad',
    @State = 'Telangana',
    @Country = 'India',
    @ZipCode = '500001',
    @PaymentType = 'Online',
    @Status = 'Active',
    @UserId = 1001;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateSupplier]
(
    @Token         VARCHAR(1000) = '',
    @Id            BIGINT = 0,
    @CompanyName   VARCHAR(255),
    @ContactPerson VARCHAR(255) = '',
    @Email         VARCHAR(255) = '',
    @PhoneNumber   VARCHAR(20) = '',
	@AlternativePhoneNumber   VARCHAR(20) = '',
    @AddressLine1  VARCHAR(MAX) = '',
    @AddressLine2  VARCHAR(MAX) = '',
    @City          VARCHAR(200) = '',
    @State         VARCHAR(200) = '',
    @Country       VARCHAR(200) = '',
    @ZipCode       VARCHAR(200) = '',
    @PaymentType   VARCHAR(100) = '',
    @Status        VARCHAR(50) = '',
    @UserId        BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

	IF EXISTS(SELECT 1 FROM Supplier WHERE CompanyName = @CompanyName AND Id <> @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'CompanyName' AS Field, 'Company Name already exists' AS Message;
        RETURN;
    END

    IF EXISTS(SELECT 1 FROM Supplier WHERE Email = @Email AND Id <> @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Email' AS Field, 'Email already exists' AS Message;
        RETURN;
    END

    IF EXISTS(SELECT 1 FROM Supplier WHERE PhoneNumber = @PhoneNumber AND Id <> @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'PhoneNumber' AS Field, 'Phone Number already exists' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id > 0
        BEGIN
            UPDATE Supplier
            SET CompanyName   = @CompanyName,
                ContactPerson = @ContactPerson,
                Email         = @Email,
                PhoneNumber   = @PhoneNumber,
				AlternativePhoneNumber = @AlternativePhoneNumber,
                AddressLine1  = @AddressLine1,
                AddressLine2  = @AddressLine2,
                City          = @City,
                State         = @State,
                Country       = @Country,
                ZipCode       = @ZipCode,
                PaymentType   = @PaymentType,
                Status        = @Status,
                ModifiedBy    = @UserId,
                ModifiedOn    = @now
            WHERE Id = @Id;

            SELECT 1 AS Status, NULL AS Field, 'Supplier updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Supplier (CompanyName, ContactPerson, Email, PhoneNumber, AlternativePhoneNumber, AddressLine1, AddressLine2, City, State, Country, ZipCode, PaymentType, Status, CreatedBy, CreatedOn)
            VALUES (@CompanyName, @ContactPerson, @Email, @PhoneNumber, @AlternativePhoneNumber, @AddressLine1, @AddressLine2, @City, @State, @Country, @ZipCode, @PaymentType, @Status, @UserId, @now);

            SELECT 1 AS Status, NULL AS Field, 'Supplier inserted successfully' AS Message;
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

        EXEC dbo.PRO_Execptionlog @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
