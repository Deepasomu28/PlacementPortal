
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateStock]
GO

/*

-- Insert
EXEC PRO_UpdateStock 
    @Token = '',
    @Id = 0,
    @ProductId = 164,
    @SupplierId = 30,
    @BatchNumber = 'BN00034',
    @UOM = 'Box',
    @Quantity = 10,
    @ItemQuantity = 10,
    @WayofSale = 'Strip',
    @Location = 'Sowbakiya Lakshmi St, Chennai, Tamil Nadu, India - 600732',
    @MFD = '2025-12-03',
    @ExpiredDate = '2025-12-30',
    @Description = 'Test',
    @PurchaseRate = 100.00,
    @RetailPrice = 200.00,
    @MRP = 300.00,
    @IsReadyToSale = 0,
    @TotalQuantity = 100,
    @UserId = 1030;



-- Update
EXEC PRO_UpdateStock 
    @Token = '',
    @Id = 106,
    @ProductId = 173,
    @SupplierId = 30,
    @BatchNumber = 'ATE123',
    @UOM = 'Strip',
    @Quantity = 2,
    @ItemQuantity = 80,
    @WayofSale = 'Tablet',
    @Location = 'Sowbakiya Lakshmi St, Chennai, Tamil Nadu, India - 600732',
    @MFD = '2025-10-01',
    @ExpiredDate = '2028-10-01',
    @Description = 'Treatment of Angina (heart-related chest pain) Treatment of Arrhythmia Prevention of Heart attack Treatment of Hypertension (high blood pressure)',
    @PurchaseRate = 18.00,
    @RetailPrice = 20.00,
    @MRP = 28.00,
    @IsReadyToSale = 1,
    @TotalQuantity = 1187,
    @UserId = 1030;



*/


CREATE PROCEDURE [dbo].[PRO_UpdateStock]
(
    @Token         VARCHAR(1000) = '',
    @Id            BIGINT = 0,
    @ProductId     BIGINT=1,
    @SupplierId    BIGINT=2,
    @BatchNumber   VARCHAR(255)='',
    @UOM           VARCHAR(50) = NULL,
    @Quantity      BIGINT = 0,
    @ItemQuantity  BIGINT = 0,
    @WayofSale     VARCHAR(50) = NULL,
    @Location      VARCHAR(255) = NULL,
    @MFD           DATE='',
    @ExpiredDate   DATE='',
    @Description   VARCHAR(MAX) = NULL,
	@PurchaseRate  DECIMAL(10,2) = 0,
    @RetailPrice   DECIMAL(10,2) = 0,
    @MRP           DECIMAL(10,2) = 0,
	@IsReadyToSale BIT =0,
	@TotalQuantity BIGINT = 0,
    @UserId        BIGINT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid token' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

		-- Check duplicate stock
		IF EXISTS (
			SELECT 1
			FROM Stock
			WHERE 
				ProductId   = @ProductId
				AND SupplierId = @SupplierId
				AND BatchNumber = @BatchNumber
				AND IsDeleted = 0
				AND (@Id = 0 OR Id <> @Id) 
		)
		BEGIN
			ROLLBACK TRANSACTION;
			SELECT 0 AS Status, 'Stock already exists with same Product' AS Message;
			RETURN;
		END


        IF(@Id > 0)
        BEGIN
            UPDATE Stock
            SET 
                ProductId    = @ProductId,
                SupplierId   = @SupplierId,
                BatchNumber  = @BatchNumber,
                UOM          = @UOM,
                Quantity     = @Quantity,
                ItemQuantity = @ItemQuantity,
				TotalQuantity = @TotalQuantity,
                WayofSale    = @WayofSale,
                Location     = @Location,
                MFD          = @MFD,
                ExpiredDate  = @ExpiredDate,
                Description  = @Description,
				 PurchaseRate  = @PurchaseRate,
                RetailPrice   = @RetailPrice,
                MRP           = @MRP,
				IsReadyToSale=@IsReadyToSale,
                ModifiedBy   = @UserId,
                ModifiedOn   = @now
            WHERE Id = @Id;

            SELECT 1 AS Status, 'Stock updated successfully' AS Message;
        END
        ELSE
        BEGIN
            INSERT INTO Stock (
                ProductId, SupplierId, BatchNumber, UOM, Quantity, ItemQuantity,TotalQuantity,
                WayofSale, Location, MFD, ExpiredDate, Description,PurchaseRate, RetailPrice, MRP,IsReadyToSale, 
                CreatedBy, CreatedOn
            )
            VALUES (
                @ProductId, @SupplierId, @BatchNumber, @UOM, @Quantity, @ItemQuantity,@TotalQuantity,
                @WayofSale, @Location, @MFD, @ExpiredDate, @Description,@PurchaseRate, @RetailPrice, @MRP,@IsReadyToSale,
                @UserId, @now
            );

            SELECT 1 AS Status, 'Stock inserted successfully' AS Message;
        END

        COMMIT TRANSACTION;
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
            @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Error occurred while processing the request' AS Message;
    END CATCH
END
GO



