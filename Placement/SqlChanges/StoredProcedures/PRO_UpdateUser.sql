
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateUser]
GO

/*

-- Insert 
EXEC PRO_UpdateUser @Token = '', @Id = 0, @Email = 'karthik@yopmail.com', @Name = 'Karthik', @Phone = '9876543210', @RoleId = 74,
    @AddressLine1 = '123 Main Street', @AddressLine2 = 'Apt 4B', @City = 'Surat', @State = 'Gujarat', @Country = 'India', @ZipCode = '395010',
    @IsAdmin = 0, @IsActive = 1, @IsLocked = 0, @ProfilePic = 'profile1.jpg', @EmployeeId = 'EMP002', @UserId = 1082;

-- Update 
EXEC PRO_UpdateUser @Token = '', @Id = 1003, @Email = 'test1003@yopmail.com', @Name = 'Test1003', @Phone = '9876543212', @RoleId = 2,
    @AddressLine1 = '789 Park Ave', @AddressLine2 = 'Block C', @City = 'Chennai', @State = 'Tamil Nadu', @Country = 'India', @ZipCode = '600001',
    @IsAdmin = 0, @IsActive = 1, @IsLocked = 0, @ProfilePic = 'profile3.jpg', @EmployeeId = 'EMP003', @UserId = 1000;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateUser]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @Email        VARCHAR(100) = '',
    @Name         VARCHAR(100) = '',
    @Phone        VARCHAR(20) = '',
    @RoleId       BIGINT = 0,
    @AddressLine1 VARCHAR(MAX) = '',
    @AddressLine2 VARCHAR(MAX) = '',
    @City         VARCHAR(200) = '',
    @State        VARCHAR(200) = '',
    @Country      VARCHAR(200) = '',
    @ZipCode      VARCHAR(200) = '',
    @IsAdmin      BIT = 0,
    @IsActive     BIT = 1,
    @IsLocked     BIT = 0,
    @ProfilePic   VARCHAR(MAX) = '',
    @EmployeeId   VARCHAR(200) = '',
    @UserId       BIGINT = 0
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

    IF EXISTS (SELECT 1 FROM UserProfile WHERE Email = @Email AND Id <> @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Email already exists' AS Message;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM UserProfile WHERE EmployeeId = @EmployeeId AND Id <> @Id AND CreatedBy = @UserId AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'EmployeeId already exists' AS Message;
        RETURN;
    END


    BEGIN TRY
        BEGIN TRANSACTION

        
        IF (@Id > 0)
        BEGIN
            UPDATE UserProfile
            SET Email        = @Email,
                Name         = @Name,
                Phone        = @Phone,
                RoleId       = @RoleId,
                AddressLine1 = @AddressLine1,
                AddressLine2 = @AddressLine2,
                City         = @City,
                State        = @State,
                Country      = @Country,
                ZipCode      = @ZipCode,
                IsAdmin      = @IsAdmin,
                IsActive     = @IsActive,
                IsLocked     = @IsLocked,
                ProfilePic   = @ProfilePic,
                EmployeeId   = @EmployeeId,
                ModifiedBy   = @UserId,
                ModifiedOn   = @now
            WHERE Id = @Id;

            SELECT 1 AS Status, 'User updated successfully' AS Message;
        END
        ELSE 
        BEGIN
            INSERT INTO UserProfile
            (
                Email, Name, Phone, RoleId, AddressLine1, AddressLine2,
                City, State, Country, ZipCode, IsAdmin, IsActive, IsLocked,
                ProfilePic, EmployeeId, CreatedBy, CreatedOn
            )
            VALUES
            (
                @Email, @Name, @Phone, @RoleId, @AddressLine1, @AddressLine2,
                @City, @State, @Country, @ZipCode, @IsAdmin, @IsActive, @IsLocked,
                @ProfilePic, @EmployeeId, @UserId, @now
            );

            SELECT 1 AS Status, 'User added successfully' AS Message;
        END

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        DECLARE @ErrorState INT,
                @ErrorSeverity INT,
                @ErrorLine INT,
                @ErrorNumber INT,
                @ErrorProcedure NVARCHAR(200),
                @ErrorMessage NVARCHAR(MAX);

        ROLLBACK TRANSACTION

        SELECT  @ErrorState     = ERROR_STATE(),
                @ErrorSeverity  = ERROR_SEVERITY(),
                @ErrorLine      = ERROR_LINE(),
                @ErrorNumber    = ERROR_NUMBER(),
                @ErrorProcedure = ERROR_PROCEDURE(),
                @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber,
                                  @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
