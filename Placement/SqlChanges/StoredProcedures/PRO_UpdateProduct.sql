
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateProduct]
GO

/*

--insert
EXEC PRO_UpdateProduct 
    @Token = '', 
    @Id = 0,
	@BrandName = 'Paracetamol',
    @CombinationName = 'Paracetamol 500mg',
    @TherapeuticArea = 'Pain Relief',
    @SKU = 'PARA-500',
    @DosageForm = 'Tablet',
    @Strength = '500mg',
    @Status = 'Active',
    @LowStockAlertThreshold = 20,
    @Description = 'Used for pain relief and fever',
	@ProductImage = 'product1.jpg',
    @UserId = 1001;
	
--update 
	EXEC PRO_UpdateProduct 
    @Token = '', 
    @Id = 35, 
    @BrandName = 'Paracetamol',
    @CombinationName = 'Paracetamol 650mg',
    @TherapeuticArea = 'Pain Relief',
    @SKU = 'PARA-650',
    @DosageForm = 'Tablet',
    @Strength = '650mg',
    @Status = 'Active',
    @LowStockAlertThreshold = 15,
    @Description = 'Higher dosage for severe pain',
    @ProductImage = 'product12.jpg',
    @UserId = 1001;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateProduct]
(
    @Token                  VARCHAR(1000) = '',
    @Id                     BIGINT = 0,
    @BrandName              VARCHAR(255) = '',
    @CombinationName        VARCHAR(255) = '',
    @TherapeuticArea        VARCHAR(255) = '',
    @SKU                    VARCHAR(255),
    @DosageForm             VARCHAR(255) = '',
    @Strength               VARCHAR(255) = '',
    @Status                 VARCHAR(50) = '',
    @LowStockAlertThreshold INT = 10,
    @Description            VARCHAR(MAX) = '',
	@ProductImage					VARCHAR(MAX) = '',
    @UserId                 BIGINT = 0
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

	IF EXISTS(SELECT 1 FROM Products WHERE SKU = @SKU AND Id <> @Id AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'SKU' AS Field, 'SKU already exists' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id > 0
        BEGIN
            UPDATE Products
            SET 
			    BrandName              = @BrandName,
				CombinationName        = @CombinationName,
                TherapeuticArea        = @TherapeuticArea,
                SKU                    = @SKU,
                DosageForm             = @DosageForm,
                Strength               = @Strength,
                Status                 = @Status,
                LowStockAlertThreshold = @LowStockAlertThreshold,
                Description            = @Description,
				ProductImage		   = @ProductImage,
                ModifiedBy             = @UserId,
                ModifiedOn             = @now
            WHERE Id = @Id;

            SELECT 1 AS Status, NULL AS Field, 'Product updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Products 
                (BrandName, CombinationName, TherapeuticArea, SKU, DosageForm, Strength, Status, LowStockAlertThreshold, Description,ProductImage, CreatedBy, CreatedOn)
            VALUES 
                (@BrandName, @CombinationName, @TherapeuticArea, @SKU, @DosageForm, @Strength, @Status, @LowStockAlertThreshold, @Description,@ProductImage, @UserId, @now);

            SELECT 1 AS Status, NULL AS Field, 'Product inserted successfully' AS Message;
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
