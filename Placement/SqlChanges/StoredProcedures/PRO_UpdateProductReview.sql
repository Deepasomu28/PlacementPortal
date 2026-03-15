
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

DROP PROCEDURE IF EXISTS [dbo].[PRO_UpdateProductReview]
GO

/*
-- Insert Example
EXEC PRO_UpdateProductReview 
    @Token = '',
    @PharmacyId = 21,
    @ProductId = 151,
    @Rating = 3.0,
    @Comment = 'Good quality product';
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_UpdateProductReview]
(
    @Token       VARCHAR(1000) = '',
    @PharmacyId  BIGINT = 0,
    @ProductId   BIGINT = 0,
    @Rating      DECIMAL(10,2),
    @Comment     VARCHAR(MAX) = NULL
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

    IF NOT EXISTS(SELECT 1 FROM Pharmacy WHERE Id = @PharmacyId AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Pharmacy' AS Message;
        RETURN;
    END

    IF NOT EXISTS(SELECT 1 FROM Products WHERE Id = @ProductId AND IsDeleted = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Product' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO ProductReviews
            (ProductId, PharmacyId, Rating, Comment, ReviewDate, CreatedBy, CreatedOn)
        VALUES
            (@ProductId, @PharmacyId, @Rating, @Comment, @now, @PharmacyId, @now);

        COMMIT TRANSACTION;

        SELECT 1 AS Status, NULL AS Field, 'Review added successfully' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        DECLARE 
            @ErrorState INT = ERROR_STATE(),
            @ErrorSeverity INT = ERROR_SEVERITY(),
            @ErrorLine INT = ERROR_LINE(),
            @ErrorNumber INT = ERROR_NUMBER(),
            @ErrorProcedure NVARCHAR(200) = ERROR_PROCEDURE(),
            @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();

        EXEC dbo.PRO_Execptionlog 
            @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber,
            @ErrorProcedure, @ErrorMessage, @PharmacyId, @now, NULL;

        SELECT 0 AS Status, 'Invalid' AS Message;
    END CATCH
END
GO
