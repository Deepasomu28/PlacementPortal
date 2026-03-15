
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_JoinAgency]
GO

/*

EXEC dbo.PRO_JoinAgency 
    @Token = '',                  
    @PharmacyId = 45, 
    @AgencyId = 1081, 
    @Note = 'Looking to partner for regular medicine supply';

	select * from JoinAgency Where PharmacyId = 45 AND AgencyId = 1081;


*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_JoinAgency]
(
    @Token       VARCHAR(1000) = '',
	@PharmacyId  BIGINT = 0,
    @AgencyId    BIGINT = 0,
    @Note        VARCHAR(255) = ''
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();
    DECLARE @RequestId BIGINT;
	DECLARE @AgencyName VARCHAR(255);
	DECLARE @LicenseNumber NVARCHAR(100);

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;
    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid token' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM UserProfile WHERE Id = @AgencyId AND IsDeleted = 0)
        BEGIN
            SELECT 0 AS Status, 'Agency not found' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF NOT EXISTS (SELECT 1 FROM Pharmacy WHERE Id = @PharmacyId AND IsDeleted = 0)
        BEGIN
            SELECT 0 AS Status, 'Pharmacy not found' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF EXISTS (
            SELECT 1 
            FROM JoinAgency 
            WHERE PharmacyId = @PharmacyId 
              AND AgencyId = @AgencyId 
              AND IsDeleted = 0 
              AND Status IN ('Pending', 'Approved')
        )
        BEGIN
            SELECT 0 AS Status, 'Join request already exists or already approved' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        SELECT 
            @AgencyName = CompanyName,
            @LicenseNumber = LicenseNumber
        FROM Settings
        WHERE UserId = @AgencyId;

        IF EXISTS (
            SELECT 1
            FROM JoinAgency
            WHERE PharmacyId = @PharmacyId
              AND AgencyId = @AgencyId
              AND IsDeleted = 0
		      AND Status IN ('Rejected', 'Left')
        )
        BEGIN
		SELECT TOP 1 
			@RequestId = Id
		FROM JoinAgency
		WHERE PharmacyId = @PharmacyId
		AND AgencyId = @AgencyId
		AND IsDeleted = 0
		AND Status IN ('Rejected', 'Left')
		ORDER BY Id DESC;

            UPDATE JoinAgency
            SET 
                Note = @Note,
                Reason = NULL,
                PreviousStatus = Status,
                Status = 'Pending',
                NewStatus = 'Pending',
                RequestedAt = @now,
                LeftAt = NULL,
                ModifiedOn = @now,
                ModifiedBy = @PharmacyId
            WHERE Id = @RequestId;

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
                @AgencyId,
                'Join Request Re-submitted',
                CONCAT(
                    'Pharmacy has re-submitted a join request: ',
                    @AgencyName, ' (License: ', @LicenseNumber, ').'
                ),
                'JoinAgency',
                @RequestId,
                'JoinAgency',
                'Agency',
                @PharmacyId,
                @now
            );
            COMMIT TRANSACTION;
            SELECT 1 AS Status, 'Join request re-submitted successfully' AS Message;
            RETURN;
        END;

        INSERT INTO JoinAgency 
        (
            AgencyId, PharmacyId, Note, Status, RequestedAt, CreatedOn, CreatedBy
        )
        VALUES 
        (
            @AgencyId, @PharmacyId, @Note, 'Pending', @now, @now, @PharmacyId
        );

        SET @RequestId = SCOPE_IDENTITY();
       
	   -- Insert notification to notify the agency admin (or owner)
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
			@AgencyId,  
			'New Join Request',
            CONCAT(
                'Pharmacy has requested to join your agency: ', 
                @AgencyName, ' (License: ', @LicenseNumber, ').'
            ),
			'JoinAgency',
			@RequestId,
			'JoinAgency',
			'Agency',
			@PharmacyId,
			@now
		);

        COMMIT TRANSACTION;

		SELECT 1 AS Status, 'Join request sent successfully' AS Message;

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
            @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH;
END
GO