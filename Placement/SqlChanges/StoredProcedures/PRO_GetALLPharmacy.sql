
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetALLPharmacy]
GO

/*

EXEC [PRO_GetALLPharmacy] @Token = '',@AgencyId=1030;

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetALLPharmacy]
(
    @Token  VARCHAR(1000) = '',
	@AgencyId BIGINT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsValid BIT = 0;

    EXEC PRO_UpdateAccessToken @Token = @Token, @IsValid = @IsValid OUTPUT;

    IF (@IsValid = 0)
    BEGIN
        SELECT 0 AS Status, 'Invalid Token' AS Message;
        RETURN;
    END

    SELECT 1 AS Status, 'Pharmacy fetched successfully' AS Message;

    SELECT 
    P.Id AS PharmacyId,
    P.PharmacyName
FROM 
    joinagency A
INNER JOIN 
    Pharmacy P ON A.PharmacyId = P.Id
WHERE 
    A.AgencyId = @AgencyId 
    AND A.Status = 'Approved'
    AND A.IsDeleted = 0
    AND P.IsDeleted = 0
ORDER BY 
    P.PharmacyName;

END
GO