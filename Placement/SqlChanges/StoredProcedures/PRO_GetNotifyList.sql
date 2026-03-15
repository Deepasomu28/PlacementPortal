
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS [dbo].[PRO_GetNotifyList]
GO

/*
EXEC [PRO_GetNotifyList] @Token = '', @UserId = 1080;
*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_GetNotifyList]
(
    @Token   VARCHAR(1000) = '',
    @UserId  BIGINT = 0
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
    END;

    SELECT 1 AS Status, 'Notification fetched successfully' AS Message;

  SELECT 
        N.Id, 
        N.Title,
        N.NotificationType,
        N.IsRead,
        N.UserType,
		N.CreatedOn,
		N.Message
    FROM dbo.Notification N
    WHERE N.IsDeleted = 0 
      AND N.IsRead = 0
       AND
		(
			N.UserId = @UserId
			OR
			(
				N.CreatedBy = @UserId
				AND N.UserType = 'Pharmacy'
				AND N.NotificationType IN ('PharmacyRequest','OrderStatus')
			)
	  )
	ORDER BY N.CreatedOn DESC;

      --AND EXISTS (
      --      SELECT 1 
      --      FROM dbo.UserProfile U
      --      WHERE U.Id = @UserId 
      --        AND U.IsAdmin = 1
      --);




END
GO
