
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateOrderCart];
GO

/*

-- Add/Update product
EXEC PRO_UpdateOrderCart 
    @Token = '',
    @PharmacyId = 23,
    @ProductId = 154,
    @Quantity = 1;


-- Remove product
EXEC PRO_UpdateOrderCart
    @Token = '',
    @PharmacyId = 1,
    @ProductId = 7,
    @Quantity = 0;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateOrderCart]
(
    @Token          VARCHAR(1000) = '',
    @PharmacyId     BIGINT,
    @ProductId      BIGINT,
    @Quantity       INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @Now DATETIME2(7) = GETUTCDATE();
    DECLARE @CartId BIGINT = NULL;
    DECLARE @AgencyId BIGINT = NULL;
	DECLARE @DiscountId BIGINT = NULL;
	DECLARE @StockId BIGINT = NULL;
    DECLARE @Price DECIMAL(18,2) = 0;
    DECLARE @TaxPercent DECIMAL(18,2) = 0;
    DECLARE @TaxAmount DECIMAL(18,2) = 0;
    DECLARE @Total DECIMAL(18,2) = 0;
    DECLARE @TotalWithTax DECIMAL(18,2) = 0;
	DECLARE @ActionMessage VARCHAR(100) = '';
	DECLARE @SubTotal DECIMAL(18,2) = 0;
    DECLARE @Tax DECIMAL(18,2) = 0;
    DECLARE @GrandTotal DECIMAL(18,2) = 0;


    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid token' AS Message;
        RETURN;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @CartId = Id 
        FROM Cart 
        WHERE PharmacyId = @PharmacyId AND Status = 'Active' AND IsDeleted = 0;

        IF @CartId IS NULL
        BEGIN
            INSERT INTO Cart (PharmacyId, SubTotal, Tax, GrandTotal, Status, CreatedBy)
            VALUES (@PharmacyId, 0.00, 0.00, 0.00, 'Active', @PharmacyId);

            SET @CartId = SCOPE_IDENTITY();
            SET @ActionMessage = 'Cart inserted successfully';
        END

        SELECT 
		    @StockId = S.Id,
            @AgencyId = S.CreatedBy,        
            @Price = S.RetailPrice,
            @TaxPercent = ISNULL(S.TaxPercent, 0.00)
        FROM Stock S
        WHERE S.ProductId = @ProductId AND S.IsDeleted = 0;

        SET @TaxAmount = ROUND((@Price * @Quantity * @TaxPercent / 100), 2);
        SET @Total = @Price * @Quantity;
        SET @TotalWithTax = @Total + @TaxAmount;

        IF @Quantity = 0
        BEGIN
            UPDATE CartItems
            SET 
                IsDeleted = 1,
                ModifiedBy = @PharmacyId,
                ModifiedOn = @Now
            WHERE CartId = @CartId AND ProductId = @ProductId;
            SET @ActionMessage = 'Cart removed successfully';

        END
        ELSE
        BEGIN
            IF EXISTS (SELECT 1 FROM CartItems WHERE CartId = @CartId AND ProductId = @ProductId)
            BEGIN
                UPDATE CartItems
                SET Quantity = @Quantity,
                    Price = @Price,
                    TaxPercent = @TaxPercent,
                    TaxAmount = @TaxAmount,
                    Total = @Total,
                    TotalWithTax = @TotalWithTax,
                    ModifiedBy = @PharmacyId,
                    ModifiedOn = @Now,
                    IsDeleted = 0
                WHERE CartId = @CartId AND ProductId = @ProductId;
                SET @ActionMessage = 'Cart updated successfully';
            END
            ELSE
            BEGIN
                INSERT INTO CartItems
					(CartId, AgencyId, ProductId, PharmacyId, DiscountId, StockId, Quantity, Price, TaxPercent, TaxAmount, Total, TotalWithTax, CreatedBy)
				VALUES
					(@CartId, @AgencyId, @ProductId, @PharmacyId, @DiscountId, @StockId, @Quantity, @Price, @TaxPercent, @TaxAmount, @Total, @TotalWithTax, @PharmacyId);
					 IF @ActionMessage = '' SET @ActionMessage = 'Cart updated successfully';

            END
        END

		SELECT 
			@SubTotal = ISNULL(SUM(CI.Total), 0),
			@Tax = ISNULL(SUM(CI.TaxAmount), 0),
			@GrandTotal = ISNULL(SUM(CI.TotalWithTax), 0)
		FROM CartItems CI
		WHERE CI.CartId = @CartId AND CI.IsDeleted = 0;

		UPDATE Cart
		SET 
			SubTotal = @SubTotal,
			Tax = @Tax,
			GrandTotal = @GrandTotal,
			ModifiedOn = @Now,
			ModifiedBy = @PharmacyId
		WHERE Id = @CartId;

        
        COMMIT TRANSACTION;

        SELECT 1 AS Status, @ActionMessage AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE @ErrorState INT,
                @ErrorSeverity INT,
                @ErrorLine INT,
                @ErrorNumber INT,
                @ErrorProcedure NVARCHAR(200),
                @ErrorMessage NVARCHAR(MAX);

        SELECT  @ErrorState     = ERROR_STATE(),
                @ErrorSeverity  = ERROR_SEVERITY(),
                @ErrorLine      = ERROR_LINE(),
                @ErrorNumber    = ERROR_NUMBER(),
                @ErrorProcedure = ERROR_PROCEDURE(),
                @ErrorMessage   = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber,
            @ErrorProcedure, @ErrorMessage, @PharmacyId, @Now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
