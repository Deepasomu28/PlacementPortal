
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateOrders]
GO

/*
EXEC dbo.PRO_UpdateOrders 
    @Token              = '',
    @Id                 = 0,
    @CustomerName       = 'Chandu',
    @OrderDate          = '2025-11-25',
    @PrescriptionStatus = 'Verified',
    @PhoneNumber        = '9876543210',
    @AddressLine1       = 'Flat 302, Green Meadows',
    @AddressLine2       = 'Near City Park',
    @City               = 'Hyderabad',
    @State              = 'Telangana',
    @Country            = 'India',
    @ZipCode            = '500081',
    @Items              = '[
        {
          "ProductId": 148,
          "Unit": "Strip",
          "Quantity": 2,
          "Price": 150.00,
          "Discount": 10.00,
          "GST": 0,
          "GrandTotal": 290.00
        },
        {
          "ProductId": 151,
          "Unit": "Bottle",
          "Quantity": 1,
          "Price": 220.00,
          "Discount": 0,
          "GST": 0,
          "GrandTotal": 220.00
        }
    ]',
    @TotalAmount        = 510.00,
    @Prescription       = '',
    @Notes              = 'Deliver after 6 PM, please call before reaching.',
    @DeliveryType       = 'Online',
    @DeliveryStatus     = 'Delivered',
    @DeliveryPerson     = 'Suresh',
    @DeliveryDate       = '2025-11-25',
    @DeliveryProof      = 'Signed by customer at gate',
    @PaymentStatus      = 'Paid',
    @PaymentMethod      = 'UPI',
    @IsConfirm          = 1,     
    @UserId             = 1029;

	//Update
		EXEC dbo.PRO_UpdateOrders 
    @Token              = '',
    @Id                 = 23,                         
    @CustomerName       = 'Ravi Kumar',
    @OrderDate          = '2025-08-07',
    @PrescriptionStatus = 'Verified',
    @PhoneNumber        = '9876543210',
    @AddressLine1       = 'Flat 302, Green Meadows',
    @AddressLine2       = 'Near City Park',
    @City               = 'Hyderabad',
    @State              = 'Telangana',
    @Country            = 'India',
    @ZipCode            = '500081',
    @Items              = '[
        {
          "ProductId": 148,
          "Unit": "Strip",
          "Quantity": 4,
          "Price": 150.00,
          "Discount": 10.00,
          "GST": 0,
          "GrandTotal": 290.00
        },
        {
          "ProductId": 151,
          "Unit": "Bottle",
          "Quantity": 5,
          "Price": 220.00,
          "Discount": 0,
          "GST": 0,
          "GrandTotal": 220.00
        }
    ]',
    @TotalAmount        = 510.00,
    @Prescription       = '',
    @Notes              = 'Order Not dispatched',
    @DeliveryType       = 'Offline',
    @DeliveryStatus     = 'Delivered',
    @DeliveryPerson     = 'Suresh',
    @DeliveryDate       = '2025-11-25',
    @DeliveryProof      = 'Not Yet Delivered',
    @PaymentStatus      = 'Pending',
    @PaymentMethod      = 'Cash',
    @IsConfirm          = 1,       
    @UserId             = 1029;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateOrders]
(
    @Token              VARCHAR(1000) = '',
    @Id                 BIGINT = 0,
    @CustomerName       VARCHAR(255) = '',
    @OrderDate          DATE='',
    @PrescriptionStatus VARCHAR(50) = '',
    @PhoneNumber        VARCHAR(20) = '',
    @AddressLine1       VARCHAR(MAX) = '',
    @AddressLine2       VARCHAR(MAX) = '',
    @City               VARCHAR(200) = '',
    @State              VARCHAR(200) = '',
    @Country            VARCHAR(200) = '',
    @ZipCode            VARCHAR(200) = '',
    @TotalAmount        DECIMAL(15,2) = 0,
    @PaymentStatus      VARCHAR(50) = '',
    @PaymentMethod      VARCHAR(50) = '',
    @DeliveryType       VARCHAR(50) = '',
    @DeliveryStatus     VARCHAR(50) = '',
    @DeliveryPerson     VARCHAR(255) = '',
    @DeliveryDate       DATE = '',
    @DeliveryProof      VARCHAR(MAX) = '',
	@Items              NVARCHAR(MAX) = NULL,
    @Prescription       VARCHAR(MAX) = '',
    @Notes              VARCHAR(MAX) = '',  
    @IsConfirm          INT = 0,        
    @UserId             BIGINT = 0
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

        IF(@OrderDate IS NULL)
            SET @OrderDate = @now;

		DECLARE @OrderItems TABLE
		(
			ProductId BIGINT,
			Quantity   DECIMAL(18,2)
		);

		IF (ISNULL(@Items, N'') <> N'')
		BEGIN
			;WITH Parsed AS
			(
				SELECT
					j.ProductIdRaw,
					j.QuantityRaw
				FROM OPENJSON(@Items)
				WITH
				(
					ProductIdRaw NVARCHAR(50) '$.ProductId',
					QuantityRaw  NVARCHAR(50) '$.Quantity'
				) AS j
			)
			INSERT INTO @OrderItems (ProductId, Quantity)
			SELECT
				TRY_CAST(ProductIdRaw AS BIGINT),
				TRY_CAST(QuantityRaw AS  DECIMAL(18,2))
			FROM Parsed
			WHERE TRY_CAST(ProductIdRaw AS BIGINT) IS NOT NULL
			  AND TRY_CAST(QuantityRaw AS  DECIMAL(18,2)) IS NOT NULL;
		END


        IF(@Id > 0)
        BEGIN
            -- Update existing order
            UPDATE Orders
            SET
                CustomerName       = @CustomerName,
                OrderDate          = @OrderDate,
                PrescriptionStatus = @PrescriptionStatus,
                PhoneNumber        = @PhoneNumber,
                AddressLine1       = @AddressLine1,
                AddressLine2       = @AddressLine2,
                City               = @City,
                State              = @State,
                Country            = @Country,
                ZipCode            = @ZipCode,
                TotalAmount        = @TotalAmount,
                PaymentStatus      = @PaymentStatus,
                PaymentMethod      = @PaymentMethod,
                DeliveryType       = @DeliveryType,
                DeliveryStatus     = @DeliveryStatus,
                DeliveryPerson     = @DeliveryPerson,
                DeliveryDate       = @DeliveryDate,
                DeliveryProof      = @DeliveryProof,
                Items              = @Items,
                Prescription       = @Prescription,
                Notes              = @Notes,                
				IsConfirm          = @IsConfirm,       
                ModifiedOn         = @now,
                ModifiedBy         = @UserId
            WHERE Id = @Id;

            SELECT 1 AS Status, 'Order updated successfully' AS Message, @Id AS OrderId;
        END
        ELSE
        BEGIN
            -- Insert new order
            INSERT INTO Orders (
                CustomerName, OrderDate, PrescriptionStatus, PhoneNumber,
                AddressLine1, AddressLine2, City, State, Country, ZipCode,
                TotalAmount, PaymentStatus, PaymentMethod,
                DeliveryType, DeliveryStatus, DeliveryPerson, DeliveryDate, DeliveryProof,
                Items, Prescription, Notes,IsConfirm,                
                CreatedOn, CreatedBy
            )
            VALUES (
                @CustomerName, @OrderDate, @PrescriptionStatus, @PhoneNumber,
                @AddressLine1, @AddressLine2, @City, @State, @Country, @ZipCode,
                @TotalAmount, @PaymentStatus, @PaymentMethod,
                @DeliveryType, @DeliveryStatus, @DeliveryPerson, @DeliveryDate, @DeliveryProof,
                @Items, @Prescription, @Notes,@IsConfirm,            
                @now, @UserId
            );

            SET @Id = SCOPE_IDENTITY();

            SELECT 1 AS Status, 'Order inserted successfully' AS Message;
        END

		IF (@IsConfirm = 1 OR @DeliveryStatus = 'Delivered')
        BEGIN
            UPDATE s
            SET 
                s.ItemQuantity = CASE 
                                 WHEN s.ItemQuantity >= oi.Quantity THEN s.ItemQuantity + oi.Quantity
                                 ELSE 0
                             END,
                s.TotalQuantity = CASE 
                                      WHEN s.TotalQuantity >= oi.Quantity THEN s.TotalQuantity + oi.Quantity
                                      ELSE 0
                                  END
            FROM Stock s
            INNER JOIN @OrderItems oi
                ON s.ProductId = oi.ProductId
            WHERE s.IsDeleted = 0;
			 UPDATE Orders
				SET PaymentStatus = 'Paid'
				WHERE Id = @Id AND IsDeleted = 0;
        END

		   IF @DeliveryStatus IN ('Delivered', 'Cancelled')
        BEGIN
            INSERT INTO Notification (
                UserId, Title, Message, NotificationType, ReferenceId, EntityType, CreatedBy,UserType
            )
            VALUES (
                @UserId,
                'Order Status Update',
                CONCAT('Order #', @Id, ' has been ', @DeliveryStatus),
                'OrderStatus',
                @Id,
                'Order',
                @UserId,
				'Agency'
            );
        END
        
		   IF @PaymentStatus = 'Paid'
        BEGIN
            INSERT INTO Notification (
                UserId, Title, Message, NotificationType, ReferenceId, EntityType, CreatedBy,UserType
            )
            VALUES (
                @UserId,
                'Payment Received',
                CONCAT('Payment received for Order #', @Id, '. Amount: ', @TotalAmount),
                'Payment',
                @Id,
                'Order',
                @UserId,
				'Agency'
            );
        END

        COMMIT TRANSACTION;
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
            @ErrorProcedure, @ErrorMessage, @UserId, @now, NULL;

        SELECT 0 AS Status, 'Failed due to an internal error' AS Message;
    END CATCH
END;
GO

