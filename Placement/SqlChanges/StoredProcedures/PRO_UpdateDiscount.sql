
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateDiscount]
GO

/*

EXEC PRO_UpdateDiscount
    @Token        = '',
    @Id           = 0, 
    @DiscountName = 'Festive Offer',
    @DiscountCode = 'FEST2025',
    @DiscountType = 'Percentage',
    @StartDate    = '2025-09-15',
    @EndDate      = '2025-09-30',
    @IsActive     = 1,
    @DiscountAmount = 15.00, 
    @DiscountFor  = 'Products',
	  @Type  = 'Products',
	  @Category="",
    @ProductList  = '[
    {"ProductId": 1, "ProductName": "Amoxicillin 500mg"},
    {"ProductId": 1, "ProductName": "Paracetamol 650mg"}]',
    @UserId       = 1001;

	EXEC PRO_UpdateDiscount
    @Token        = '',
    @Id           = 2,
    @DiscountName = 'New Year Flat Discount',
    @DiscountCode = 'NY2026',
    @DiscountType = 'INR',
    @StartDate    = '2025-12-25',
    @EndDate      = '2026-01-05',
    @IsActive     = 1,
    @DiscountAmount = 200.00, 
	  @Type  = 'Products',
	  @Category="",
    @DiscountFor  = 'Products',
    @ProductList  = '[
    {"ProductId": 1, "ProductName": "Amoxicillin 500mg"},
    {"ProductId": 1, "ProductName": "Paracetamol 650mg"}]', 
    @UserId       = 1001;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateDiscount]
(
    @Token        VARCHAR(1000) = '',
    @Id           BIGINT = 0,
    @DiscountName VARCHAR(255) = '',
    @DiscountCode VARCHAR(255) = '',
    @DiscountType VARCHAR(100) = '',
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @IsActive BIT = 1,
    @DiscountAmount DECIMAL(10,2) = 0,
	    @Type VARCHAR(50) = '',          -- New
    @Category VARCHAR(200) = '',     -- New
    @Pharmacy VARCHAR(MAX) = '',
    @DiscountFor VARCHAR(100) = '',
	@DosageForm VARCHAR(200) = '',
    @ProductList VARCHAR(MAX) = '', -- JSON string 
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

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 FROM Discount
            WHERE DiscountName = @DiscountName AND Id != @Id AND IsActive = 1
        )
        BEGIN
            SELECT 0 AS Status, 'Discount name already exists' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END
		IF EXISTS (
            SELECT 1 FROM Discount
            WHERE DiscountCode = @DiscountCode
              AND Id != @Id
              AND IsActive = 1
			  AND Isdeleted = 0
        )
        BEGIN
            SELECT 0 AS Status, 'Discount code already exists' AS Message;
            ROLLBACK TRANSACTION;
            RETURN;
        END
        IF (@Id = 0)
        BEGIN
            INSERT INTO Discount
            (
                DiscountName,
                DiscountCode,
                DiscountType,
                StartDate,
                EndDate,
                IsActive,
                DiscountAmount,
				  Type,
                Category,
                DiscountFor,
				DosageForm,
                CreatedOn,
                CreatedBy
            )
            VALUES
            (
                @DiscountName,
                @DiscountCode,
                @DiscountType,
                @StartDate,
                @EndDate,
                @IsActive,
                @DiscountAmount,
				 @Type,
                @Category,
                @DiscountFor,
				@DosageForm,
                @now,
                @UserId
            );

            SET @Id = SCOPE_IDENTITY();

            SELECT 1 AS Status, 'Discount inserted successfully' AS Message;
        END
        ELSE
        BEGIN
            UPDATE Discount
            SET 
                DiscountName = @DiscountName,
                DiscountCode = @DiscountCode,
                DiscountType = @DiscountType,
                StartDate = @StartDate,
                EndDate = @EndDate,
                IsActive = @IsActive,
                DiscountAmount = @DiscountAmount,
				      Type = @Type,
                Category = @Category,
                DiscountFor = @DiscountFor,
				DosageForm = @DosageForm,
                ModifiedOn = @now,
                ModifiedBy = @UserId
            WHERE Id = @Id;

            SELECT 1 AS Status, 'Discount updated successfully' AS Message;
        END

        IF (ISNULL(LTRIM(RTRIM(@ProductList)), '') <> '')
		BEGIN

			UPDATE DiscountForProducts SET IsDeleted = 1 WHERE DiscountId = @Id;

			INSERT INTO DiscountForProducts (DiscountId, ProductId, ProductName)
			SELECT 
				@Id,
				CAST(JSON_VALUE(value, '$.ProductId') AS BIGINT),
				JSON_VALUE(value, '$.ProductName')
				FROM OPENJSON(@ProductList)
				WHERE JSON_VALUE(value, '$.ProductId') IS NOT NULL;
		END
		
		IF (ISNULL(LTRIM(RTRIM(@Pharmacy)), '') <> '')
		BEGIN

			UPDATE DiscountForPharmacy SET IsDeleted = 1 WHERE DiscountId = @Id;

			INSERT INTO DiscountForPharmacy (DiscountId, PharmacyId, PharmacyName)
			SELECT 
				@Id,
				CAST(JSON_VALUE(value, '$.PharmacyId') AS BIGINT),
				JSON_VALUE(value, '$.PharmacyName')
				FROM OPENJSON(@Pharmacy)
				WHERE JSON_VALUE(value, '$.PharmacyId') IS NOT NULL;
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
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber, @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
