
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_LeaveAgency]
GO

/*

EXEC dbo.PRO_LeaveAgency 
    @Token = '',                  
    @PharmacyId = 43, 
    @AgencyId = 1081, 
    @Reason = 'No longer ordering from this supplier.';

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_LeaveAgency]
(
    @Token       VARCHAR(1000) = '',
    @PharmacyId  BIGINT = 0,
    @AgencyId    BIGINT = 0,
    @Reason      VARCHAR(255) = ''
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();
    DECLARE @PreviousStatus VARCHAR(50);
    DECLARE @JoinId BIGINT;
    DECLARE @AgencyName VARCHAR(255);
	DECLARE @LicenseNumber NVARCHAR(100);


    /* -------------------- Token Validation -------------------- */
    EXEC dbo.PRO_UpdateAccessToken 
        @Token = @Token, 
        @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid token' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        /* -------------------- Agency Validation -------------------- */
        IF NOT EXISTS (
            SELECT 1 
            FROM UserProfile 
            WHERE Id = @AgencyId 
              AND IsDeleted = 0
        )
        BEGIN
            SELECT 0 AS Status, 'Agency not found' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* -------------------- Pharmacy Validation -------------------- */
        IF NOT EXISTS (
            SELECT 1 
            FROM Pharmacy 
            WHERE Id = @PharmacyId 
              AND IsDeleted = 0
        )
        BEGIN
            SELECT 0 AS Status, 'Pharmacy not found' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* -------------------- Active Join Check -------------------- */
        SELECT TOP 1 
            @JoinId = Id, 
            @PreviousStatus = Status
        FROM JoinAgency
        WHERE AgencyId = @AgencyId 
          AND PharmacyId = @PharmacyId
          AND IsDeleted = 0
          AND Status = 'Approved'
        ORDER BY Id DESC;

        IF (@JoinId IS NULL)
        BEGIN
            SELECT 0 AS Status, 'No active agency partnership found to leave' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* -------------------- Active Orders Check -------------------- */
        IF EXISTS
        (
            SELECT 1
            FROM MyOrders O
            WHERE O.PharmacyId = @PharmacyId
              AND O.AgencyId = @AgencyId
              AND O.IsDeleted = 0
              AND O.OrderStatus IN
              (
                  'Pending',
                  'Confirmed',
                  'Packed',
                  'OutForDelivery'
              )
        )
        BEGIN
            SELECT 
                0 AS Status,
                'You cannot leave this agency while you have active order requests.' AS Message;

            ROLLBACK TRANSACTION;
            RETURN;
        END;

        /* -------------------- Update JoinAgency -------------------- */
        UPDATE JoinAgency
        SET 
            Status = 'Left',
            Reason = @Reason,
            PreviousStatus = @PreviousStatus,
            NewStatus = 'Left',
            LeftAt = @Now,
            ModifiedOn = @Now,
            ModifiedBy = @PharmacyId
        WHERE Id = @JoinId;

        /* -------------------- Get Agency Details -------------------- */
		SELECT 
		    @AgencyName = CompanyName,
			@LicenseNumber = LicenseNumber,
			@AgencyId = UserId
		FROM Settings
		WHERE UserId = @AgencyId;

        /* -------------------- Notification -------------------- */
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
            'Pharmacy Left Your Agency',
            CONCAT(
                'A pharmacy (ID: ', @PharmacyId,
                ') has left your agency: ',
                @AgencyName,
                ' (License: ', @LicenseNumber,
                '). Reason: ', @Reason
            ),
            'LeaveAgency',
            @JoinId,
            'JoinAgency',
			'Agency',
            @PharmacyId,
            @Now
        );

        COMMIT TRANSACTION;

        SELECT 1 AS Status, 'You have left the agency successfully' AS Message;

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
