
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetDiscountDetail]
GO

/*
EXEC PRO_GetDiscountDetail @Token = '', @Id = 51, @UserId = 1080;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetDiscountDetail]
(
    @Token  VARCHAR(1000) = '',
    @Id     BIGINT = 0,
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

    IF EXISTS (SELECT 1 FROM Discount WHERE Id = @Id AND IsDeleted = 0)
    BEGIN
        SELECT 1 AS Status, 'Discount detail fetched successfully' AS Message;

        SELECT 
            Id,
            DiscountName,
            DiscountCode,
            DiscountType,
            StartDate,
            EndDate,
            IsActive,
            DiscountAmount,
			Type,
		    Category ,
            DiscountFor,
			DosageForm
        FROM Discount
        WHERE Id = @Id AND IsDeleted = 0;

		 SELECT 
			ProductId,
			ProductName
		FROM DiscountForProducts
		Where DiscountId = @Id AND IsDeleted = 0
		
		SELECT 
			PharmacyId,
			PharmacyName
		FROM DiscountForPharmacy
		Where DiscountId = @Id AND IsDeleted = 0

    END
    ELSE
    BEGIN
        SELECT 0 AS Status, 'Discount not found' AS Message;
    END
END
GO
