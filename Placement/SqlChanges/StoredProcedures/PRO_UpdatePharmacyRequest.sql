
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdatePharmacyRequest]
GO

/*

-- Approve
EXEC PRO_UpdatePharmacyRequest 
    @Token = '', 
    @AgencyId = 1081, 
    @PharmacyId = 43, 
    @Status = 'Approved', 
    @Reason = 'All documents verified';

-- Reject
EXEC PRO_UpdatePharmacyRequest 
    @Token = '', 
    @AgencyId = 1081, 
    @PharmacyId = 43, 
    @Status = 'Rejected', 
    @Reason = 'Incomplete license details.';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdatePharmacyRequest]
(
    @Token        VARCHAR(1000) = '',
    @AgencyId     BIGINT,
    @PharmacyId   BIGINT,
    @Status       VARCHAR(50),
    @Reason       NVARCHAR(500) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();
    DECLARE @JoinId BIGINT;
    DECLARE @AgencyName VARCHAR(255);
    DECLARE @LicenseNumber NVARCHAR(100);
    DECLARE @PharmacyName NVARCHAR(255);
    DECLARE @NotificationTitle NVARCHAR(255);
    DECLARE @NotificationMessage NVARCHAR(MAX);

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END;


    SELECT TOP 1 
		@JoinId = Id
    FROM JoinAgency
    WHERE PharmacyId = @PharmacyId 
      AND AgencyId = @AgencyId 
      AND IsDeleted = 0
    ORDER BY Id DESC;

    IF (@JoinId IS NULL)
    BEGIN
        SELECT 0 AS Status, 'Pharmacy request not found' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE JoinAgency
        SET 
            Status = @Status,
            Reason = @Reason,
            ModifiedBy = @AgencyId,
            ModifiedOn = @Now
        WHERE Id = @JoinId;

        SELECT 
            @AgencyName = CompanyName,
            @LicenseNumber = LicenseNumber
        FROM Settings
        WHERE UserId = @AgencyId;

        SELECT 
            @PharmacyName = PharmacyName
        FROM Pharmacy
        WHERE Id = @PharmacyId;

        IF (@Status = 'Approved')
        BEGIN
            SET @NotificationTitle = 'Agency Request Approved';
            SET @NotificationMessage = CONCAT(
                'Your request to join agency "', @AgencyName, 
                '" (License: ', @LicenseNumber, ') has been approved.'
            );
        END
        ELSE IF (@Status = 'Rejected')
        BEGIN
            SET @NotificationTitle = 'Agency Request Rejected';
            SET @NotificationMessage = CONCAT(
                'Your request to join agency "', @AgencyName, 
                '" (License: ', @LicenseNumber, ') has been rejected. Reason: ', 
                ISNULL(@Reason, 'No reason provided.')
            );
        END;

        INSERT INTO Notification
        (
            UserId, 
            Title, 
            Message, 
            NotificationType,
            ReferenceId, 
            EntityType,
			UserType,
            CreatedBy, 
            CreatedOn
        )
        VALUES
        (
            @PharmacyId,  
            @NotificationTitle,
            @NotificationMessage,
            'PharmacyRequest',
            @JoinId,
            'JoinAgency',
			'Pharmacy',
            @AgencyId,
            @Now
        );

        COMMIT TRANSACTION;

        SELECT 1 AS Status, CONCAT('Pharmacy request ', @Status, ' successfully') AS Message;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE 
            @ErrorState INT,
            @ErrorSeverity INT,
            @ErrorLine INT,
            @ErrorNumber INT,
            @ErrorProcedure NVARCHAR(200),
            @ErrorMessage NVARCHAR(MAX);

        SELECT  
            @ErrorState     = ERROR_STATE(),
            @ErrorSeverity  = ERROR_SEVERITY(),
            @ErrorLine      = ERROR_LINE(),
            @ErrorNumber    = ERROR_NUMBER(),
            @ErrorProcedure = ERROR_PROCEDURE(),
            @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, 
            @ErrorProcedure, @ErrorMessage, @AgencyId, @Now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH;
END
GO
