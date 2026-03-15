
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetOrdersDetail]
GO

/*
EXEC PRO_GetOrdersDetail @Token = '', @Id = 50, @UserId = 1085;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetOrdersDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT,
    @UserId BIGINT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;
    DECLARE @now DATETIME2(7) = GETUTCDATE();

    EXEC PRO_UpdateAccessToken @Token=@Token, @IsValid=@IsValid OUTPUT;

    IF(@IsValid = 0)
    BEGIN
        SELECT 0 AS Status,'Invalid token' AS Message;
        RETURN;
    END

    -- If record found --> return detail
    IF EXISTS (SELECT 1 FROM dbo.Orders WHERE Id=@Id AND IsDeleted=0)
    BEGIN
        SELECT 1 AS Status, 'Order detail fetched successfully' AS Message;

		SELECT 
			Id, CustomerName, OrderDate, PrescriptionStatus, PhoneNumber,
			AddressLine1, AddressLine2, City, State, Country, ZipCode,
			TotalAmount, PaymentStatus, PaymentMethod, PaymentDate,
			DeliveryType, DeliveryStatus, DeliveryPerson, DeliveryDate,
			DeliveryProof, Items AS ItemsJson, Prescription, Notes,IsConfirm,
			CASE 
				WHEN IsConfirm = 0 THEN 'Processing'
				WHEN IsConfirm = 1 THEN 'Order Confirmed'
				WHEN IsConfirm = 2 THEN 'Order Cancelled'
				ELSE 'Unknown'
			END AS ConfirmStatus,
			'Split' AS SplitData
		FROM dbo.Orders
		WHERE Id = @Id AND IsDeleted = 0;

    END
    ELSE
    BEGIN
        SELECT 0 AS Status,'Order not found' AS Message;
    END
END
GO
