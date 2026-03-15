
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateSettings]
GO

/*

--insert
EXEC PRO_UpdateSettings
    @Token = '',  
    @Id = 0,  
    @CompanyName = 'MediCare Pharma Pvt Ltd',
    @ContactPersonName = 'John Doe',
    @ContactEmail = 'john.doe@medicare.com',
    @ContactNo = '9876543210',
    @SupportEmail = 'support@medicare.com',
    @SupportContactNo = '1800123456',
     @Logo = '{"Files":null,"File":null,"DisplayFileName":"PharmaPort.png","FileType":".png","UniqueFileName":"5047afae-56cd-46d7-836e-83161af564f1.png","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/5047afae-56cd-46d7-836e-83161af564f1.png","FileIcon":null}',
    @AddressLine1 = '123, Health Street',
    @AddressLine2 = 'Near City Hospital',
    @City = 'Hyderabad',
    @State = 'Telangana',
    @Country = 'India',
    @ZipCode = '500081',
    @Rating = 4.75,
    @IsJoined = 1,
    @LicenseImage = '{"Files":null,"File":null,"DisplayFileName":"PharmaPort.png","FileType":".png","UniqueFileName":"5047afae-56cd-46d7-836e-83161af564f1.png","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/5047afae-56cd-46d7-836e-83161af564f1.png","FileIcon":null}',
    @LicenseNumber = 'LIC-12345',
    @UserId = 1001;

--update
EXEC PRO_UpdateSettings
    @Token = '',
    @Id = 1,
    @CompanyName = 'Pharma Port Pvt Ltd',
    @ContactPersonName = 'Jane Smith',
    @ContactEmail = 'jane.smith@pharmaportcom',
    @ContactNo = '9123456789',
    @SupportEmail = 'support@pharmaport.com',
    @SupportContactNo = '1800123456',
    @Logo = '{"Files":null,"File":null,"DisplayFileName":"PharmaPort.png","FileType":".png","UniqueFileName":"5047afae-56cd-46d7-836e-83161af564f1.png","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/5047afae-56cd-46d7-836e-83161af564f1.png","FileIcon":null}',
    @AddressLine1 = '456, New Health Lane',
    @AddressLine2 = 'Opp. Apollo Hospital',
    @City = 'Bengaluru',
    @State = 'Karnataka',
    @Country = 'India',
    @ZipCode = '560100',
    @Rating = 5.00,
    @IsJoined = 5,
    @LicenseImage = '{"Files":null,"File":null,"DisplayFileName":"PharmaPort.png","FileType":".png","UniqueFileName":"5047afae-56cd-46d7-836e-83161af564f1.png","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/5047afae-56cd-46d7-836e-83161af564f1.png","FileIcon":null}',
    @LicenseNumber = 'LIC-12345',
    @UserId = 1001;


*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateSettings]
(
    @Token               VARCHAR(1000) = '',
    @Id                  BIGINT = 0,
    @CompanyName         VARCHAR(255),
    @ContactPersonName   VARCHAR(255) = '',
    @ContactEmail        VARCHAR(255) = '',
    @ContactNo           VARCHAR(20) = '',
    @SupportEmail        VARCHAR(255) = '',
    @SupportContactNo    VARCHAR(20) = '',
    @Logo                VARCHAR(MAX) = '',
    @AddressLine1        VARCHAR(MAX) = '',
    @AddressLine2        VARCHAR(MAX) = '',
    @City                VARCHAR(200) = '',
    @State               VARCHAR(200) = '',
    @Country             VARCHAR(200) = '',
    @ZipCode             VARCHAR(200) = '',
    @Rating              DECIMAL(3,2) = 0,
    @IsJoined            INT = 0,
    @LicenseImage        VARCHAR(MAX) = '',
    @LicenseNumber       VARCHAR(100) = '',
	@GSTNumber       VARCHAR(15) = '',
	@CurrencyType       VARCHAR(50) = '',
    @UserId              BIGINT = 0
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

	IF NOT EXISTS (
		SELECT 1 
		FROM UserProfile 
		WHERE Id = @UserId
		  AND IsAdmin = 1
		  AND IsDeleted = 0
	)
	BEGIN
		SELECT 0 AS Status, 'Access denied' AS Message;
		RETURN;
	END

	IF (@Id > 0)
	BEGIN
		IF NOT EXISTS (
			SELECT 1
			FROM Settings
			WHERE Id = @Id
			  AND CreatedBy = @UserId
			  AND IsDeleted = 0
		)
		BEGIN
			SELECT 0 AS Status, 'Access denied' AS Message;
			RETURN;
		END
	END



    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id > 0
        BEGIN
            UPDATE Settings
            SET CompanyName        = @CompanyName,
                ContactPersonName  = @ContactPersonName,
                ContactEmail       = @ContactEmail,
                ContactNo          = @ContactNo,
                SupportEmail       = @SupportEmail,
                SupportContactNo   = @SupportContactNo,
                Logo               = @Logo,
                AddressLine1       = @AddressLine1,
                AddressLine2       = @AddressLine2,
                City               = @City,
                State              = @State,
                Country            = @Country,
                ZipCode            = @ZipCode,
                Rating             = @Rating,
                IsJoined           = @IsJoined,
                LicenseImage       = @LicenseImage,
                LicenseNumber      = @LicenseNumber,
				GSTNumber		   = @GSTNumber,
				CurrencyType       = @CurrencyType,
				UserId             = @UserId,
                ModifiedBy         = @UserId,
                ModifiedOn         = @now
            WHERE Id = @Id; 

            SELECT 1 AS Status, 'Settings updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Settings (
                CompanyName, ContactPersonName, ContactEmail, ContactNo,
                SupportEmail, SupportContactNo, Logo, AddressLine1, AddressLine2,
                City, State, Country, ZipCode, Rating, IsJoined,
                LicenseImage, LicenseNumber, GSTNumber, CurrencyType, UserId, CreatedBy, CreatedOn
            )
            VALUES (
                @CompanyName, @ContactPersonName, @ContactEmail, @ContactNo,
                @SupportEmail, @SupportContactNo, @Logo, @AddressLine1, @AddressLine2,
                @City, @State, @Country, @ZipCode, @Rating, @IsJoined,
                @LicenseImage, @LicenseNumber, @GSTNumber, @CurrencyType, @UserId, @UserId, @now
            );

            SELECT 1 AS Status, 'Settings inserted successfully' AS Message;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorState INT, @ErrorSeverity INT, @ErrorLine INT, @ErrorNumber INT,
                @ErrorProcedure NVARCHAR(200), @ErrorMessage NVARCHAR(MAX);

        ROLLBACK TRANSACTION;

        SELECT @ErrorState = ERROR_STATE(),
               @ErrorSeverity = ERROR_SEVERITY(),
               @ErrorLine = ERROR_LINE(),
               @ErrorNumber = ERROR_NUMBER(),
               @ErrorProcedure = ERROR_PROCEDURE(),
               @ErrorMessage = ERROR_MESSAGE();

               EXEC dbo.PRO_Execptionlog @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO

