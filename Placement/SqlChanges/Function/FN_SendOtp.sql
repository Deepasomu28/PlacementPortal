
GO
DROP FUNCTION IF EXISTS [dbo].[FN_SendOtp]
GO

CREATE OR ALTER FUNCTION [dbo].[FN_SendOtp] (@Filter VARCHAR(MAX))
RETURNS TABLE
AS
RETURN
    WITH LatestOTP AS (
        SELECT TOP 1 *
        FROM dbo.UserOTP
        WHERE Email = JSON_VALUE(@Filter, '$.Email')
        ORDER BY CreatedOn DESC
    )
    SELECT 
        otp.Email AS [ToEmail],
        COALESCE(u.Name, p.PharmacyName) AS [ToFullName],            
        otp.OTP AS [OTP],                  
        cs.CompanyName AS [CompanyName],    
        cs.Logo AS [Logo],                
        et.Subject AS [Subject],
        et.Body AS [Body],
        FORMAT(GETUTCDATE() AT TIME ZONE 'UTC' AT TIME ZONE 'India Standard Time', 'MM/dd/yyyy') AS [Now],
        '' AS [ConfirmLink],
        'OTP' AS [Flag]
     FROM LatestOTP otp
    LEFT JOIN dbo.UserProfile u ON u.Email = otp.Email
    LEFT JOIN dbo.Pharmacy p ON p.Email = otp.Email
    OUTER APPLY (
        SELECT TOP 1 CompanyName, Logo
        FROM dbo.Settings
    ) cs
    INNER JOIN dbo.EmailTemplate et ON et.Type = 'SendOtp';

/*  
SELECT * 
FROM dbo.FN_SendOtp('{
  "Email": "test1001@yopmail.com"
}');
  select * from Userprofile

  SELECT * 
FROM dbo.FN_SendOtp('{
  "Email": "wellness@yopmail.com"
}');
  select * From Pharmacy
*/
	
