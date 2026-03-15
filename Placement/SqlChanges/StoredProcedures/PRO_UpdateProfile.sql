
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateProfile]
GO

/*
-- Update Agency
EXEC PRO_UpdateProfile
    @Token = '',                 
    @AgencyId = 1029,                
    @PharmacyId = 0,             
    @LoginType = 'Agency',      
    @Name = 'Prakash Thumma',
    @Email = 'prakash@yopmail.com',
    @Phone = '4785961230',
    @CompanyName = 'Chandu Private LTD', 
    @Logo = '{"Files":null,"File":null,"DisplayFileName":"WhatsApp Image 2025-10-29 at 13.56.04_0e6a3e2d.jpg","FileType":".jpg","UniqueFileName":"8367cd4d-ece5-4e61-b591-d4c2762e7145.jpg","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/8367cd4d-ece5-4e61-b591-d4c2762e7145.jpg","FileIcon":null}';

	select * from Pharmacy
	select * from userprofile
	select * from settings
-- Update Pharmacy
EXEC PRO_UpdateProfile
    @Token = '',                 
    @AgencyId = 0,               
    @PharmacyId = 53,             
    @LoginType = 'Pharmacy',      
    @PharmacyName = 'Deepa',
    @OwnerName = 'Deepa s',
    @DrugLicense = '{"Files":null,"File":null,"DisplayFileName":"druglicense3.jpg","FileType":".jpg","UniqueFileName":"46227eec-93e8-4e1e-9b0d-66bcbe7e253a.jpg","FileUrl":null,"FileIcon":null}',
    @ContactNumber = '7485961230',
    @Email = 'deepa@yopmail.com',
    @ProfileImage = '{"Files":null,"File":null,"DisplayFileName":"39BD5365-18D9-40FA-981A-32CA042E9004.png","FileType":".png","UniqueFileName":"00b8d617-3d18-4dbf-bf60-875db600877b.png","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/00b8d617-3d18-4dbf-bf60-875db600877b.png","FileIcon":null,"Base64":null}',
       @Logo = '{"Files":null,"File":null,"DisplayFileName":"WhatsApp Image 2025-10-29 at 13.56.04_0e6a3e2d.jpg","FileType":".jpg","UniqueFileName":"8367cd4d-ece5-4e61-b591-d4c2762e7145.jpg","FileUrl":"https://frugalnova-images.s3.ap-south-1.amazonaws.com/blue-mormon/images/8367cd4d-ece5-4e61-b591-d4c2762e7145.jpg","FileIcon":null}',
   @GSTNumber = 'ADC123';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateProfile]
(
   @Token              VARCHAR(1000) = '',
    @AgencyId           BIGINT = 0,
    @PharmacyId         BIGINT = 0,
    @LoginType          VARCHAR(50) = '',   

    @Name               VARCHAR(255) = '',
    @PharmacyName       VARCHAR(255) = '',
    @OwnerName          VARCHAR(255) = '',
    @DrugLicense        VARCHAR(MAX) = '',
    @Email              VARCHAR(100) = '',
    @ContactNumber      VARCHAR(20) = '',
    @Phone              VARCHAR(20) = '',
    @CompanyName        VARCHAR(255) = '',
    @Logo        VARCHAR(MAX) = '',
    @ProfileImage        VARCHAR(MAX) = '',
    @GSTNumber        VARCHAR(15) = ''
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
    END;

    IF (@LoginType NOT IN ('Pharmacy', 'Agency'))
    BEGIN
        SELECT 0 AS Status, 'The login details you entered are incorrect' AS Message;
        RETURN;
    END;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF (@LoginType = 'Agency')
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.UserProfile WHERE Id = @AgencyId AND IsDeleted = 0)
            BEGIN
                UPDATE dbo.UserProfile
                SET 
                    Email          = @Email,
                    Phone          = @Phone,
                    ModifiedBy     = @AgencyId,
                    ModifiedOn     = @now
                WHERE Id = @AgencyId;

                IF EXISTS (SELECT 1 FROM dbo.Settings S WHERE S.UserId = @AgencyId AND S.IsDeleted = 0)
                BEGIN
                    UPDATE dbo.Settings
                    SET
                        CompanyName       = @CompanyName,
                        ContactPersonName = @Name,
						Logo = CASE WHEN @Logo IS NOT NULL AND @Logo <> '' THEN @Logo ELSE Logo END,
                        ModifiedBy        = @AgencyId,
                        ModifiedOn        = @now
                    WHERE UserId = @AgencyId
                      AND IsDeleted = 0;
                END

                SELECT 1 AS Status, 'Profile updated successfully' AS Message;
				SELECT 
				LTRIM(RTRIM(
					CONCAT(
						ISNULL(AddressLine1, ''),
						CASE WHEN City IS NOT NULL AND City <> '' THEN ', ' + City ELSE '' END,
						CASE WHEN State IS NOT NULL AND State <> '' THEN ', ' + State ELSE '' END,
						CASE WHEN Country IS NOT NULL AND Country <> '' THEN ', ' + Country ELSE '' END,
						CASE WHEN ZipCode IS NOT NULL AND ZipCode <> '' THEN ' - ' + ZipCode ELSE '' END
							)
						)) AS Address
					FROM dbo.UserProfile
					WHERE Id = @AgencyId
					  AND IsDeleted = 0;

            END
            ELSE
            BEGIN
				ROLLBACK TRANSACTION;
                SELECT 0 AS Status, 'Agency not found' AS Message;
			    RETURN;
            END
        END
        ELSE IF (@LoginType = 'Pharmacy')
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.Pharmacy WHERE Id = @PharmacyId AND IsDeleted = 0)
            BEGIN
                UPDATE dbo.Pharmacy
                SET 
                    PharmacyName   = @PharmacyName,
                    OwnerName      = @OwnerName,
					Logo = CASE WHEN @Logo IS NOT NULL AND @Logo <> '' THEN @Logo ELSE Logo END,
					DrugLicense = CASE WHEN @DrugLicense IS NOT NULL AND @DrugLicense <> '' THEN @DrugLicense ELSE DrugLicense END,
                    ContactNumber  = @ContactNumber,
                    Email          = @Email,
				    ProfileImage    = @ProfileImage,
	                GSTNumber      = @GSTNumber,
                    ModifiedBy     = @PharmacyId,
                    ModifiedOn     = @now
                WHERE Id = @PharmacyId;

                SELECT 1 AS Status, 'Profile updated successfully' AS Message;
				SELECT 
				LTRIM(RTRIM(
					CONCAT(
						ISNULL(AddressLine1, ''),
						CASE WHEN AddressLine2 IS NOT NULL AND AddressLine2 <> '' THEN ', ' + AddressLine2 ELSE '' END,
						CASE WHEN City IS NOT NULL AND City <> '' THEN ', ' + City ELSE '' END,
						CASE WHEN State IS NOT NULL AND State <> '' THEN ', ' + State ELSE '' END,
						CASE WHEN Country IS NOT NULL AND Country <> '' THEN ', ' + Country ELSE '' END,
						CASE WHEN ZipCode IS NOT NULL AND ZipCode <> '' THEN ' - ' + ZipCode ELSE '' END
							)
						)) AS Address
					FROM dbo.Address
					WHERE PharmacyId = @PharmacyId
					  AND IsDeleted = 0;


			END
            ELSE
            BEGIN
				ROLLBACK TRANSACTION;
                SELECT 0 AS Status, 'Pharmacy not found' AS Message;
			    RETURN;
            END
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
    END CATCH;
END;
GO