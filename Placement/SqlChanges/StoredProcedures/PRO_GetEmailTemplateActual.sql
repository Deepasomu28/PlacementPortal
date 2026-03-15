
GO
/*
Test case

DECLARE @EmailType VARCHAR(150) = 'SendOtp'
DECLARE @Filter VARCHAR(MAX) = '{"Email":"test1001@yopmail.com"}'
DECLARE @Data VARCHAR(MAX)
EXEC PRO_GetEmailTemplateActual @EmailType = @EmailType, @Filter = @Filter, @Data  = @Data OUTPUT

SELECT @Data
*/
GO
Drop   PROCEDURE IF EXISTS [dbo].[PRO_GetEmailTemplateActual]
GO
CREATE OR ALTER PROCEDURE [dbo].[PRO_GetEmailTemplateActual]
(
    @EmailType VARCHAR(150) = '',
    @Filter VARCHAR(MAX) = '',
    @Data VARCHAR(MAX) OUTPUT
)
AS
BEGIN
    DECLARE 
        @ColumnNames VARCHAR(MAX) = '',
        @query NVARCHAR(MAX) = '',
        @param NVARCHAR(1000),
        @EmailHeader NVARCHAR(MAX) = '',
        @EmailFooter NVARCHAR(MAX) = '',
        @logo NVARCHAR(MAX) = '',
        @Fields VARCHAR(MAX) = '',
        @MetaData NVARCHAR(MAX) = '';

    BEGIN TRY
        -- Get fields from template
        SET @Fields = (SELECT Fields FROM EmailTemplate WHERE Type = @EmailType);

        -- Get header/footer
        SET @EmailHeader = (SELECT Body FROM EmailTemplate WHERE Type = 'EmailHeader');
        SET @EmailFooter = (SELECT Body FROM EmailTemplate WHERE Type = 'EmailFooter');

        -- Parse table/column mapping JSON
        SET @Fields = JSON_QUERY(@Fields, '$.tables');

        -- Get logo from Settings table
        SELECT TOP 1 @logo = Logo FROM dbo.Settings WHERE IsDeleted = 0;

        -- Build dynamic column alias string from JSON
      SELECT @ColumnNames = STRING_AGG(CONCAT('[', CName, '] AS [', KName, ']'), ', ')

        FROM (
            SELECT TName, CNames
            FROM OPENJSON(@Fields)
            WITH (
                TName VARCHAR(MAX) '$.name',
                CNames NVARCHAR(MAX) '$.columns' AS JSON
            )
        ) a
        CROSS APPLY OPENJSON(a.CNames)
        WITH (
            CName VARCHAR(MAX) '$.name',
            KName VARCHAR(MAX) '$.key'
        );

        SET @ColumnNames = CONCAT(@ColumnNames, ', ');

        -- Compose final dynamic SQL query to call function
		SET @query = CONCAT(@query,'
            SELECT @Data = JSON_QUERY((','
			SELECT ',@ColumnNames,'ToEmail, 
				Flag,
				CONCAT(@EmailHeader, Body, @EmailFooter) AS Body,
				Subject,
				ConfirmLink AS [$ConfirmLink$],
				[Now] AS [$TodayDate$],
				@logo AS [$Logo$]
			FROM dbo.[FN_',@EmailType,'](@Filter)
			FOR JSON PATH
		))
        ');


        SET @param = N'@Filter VARCHAR(MAX), @EmailHeader NVARCHAR(MAX), @EmailFooter NVARCHAR(MAX), @logo NVARCHAR(MAX), @Data VARCHAR(MAX) OUTPUT';

        PRINT @query;  -- For debugging only

        EXEC sp_executesql
            @query,
            @param,
            @Filter = @Filter,
            @EmailHeader = @EmailHeader,
            @EmailFooter = @EmailFooter,
            @logo = @logo,
            @Data = @Data OUTPUT;

    END TRY
    BEGIN CATCH
        DECLARE 
            @ErrorState INT,
            @ErrorSeverity INT,
            @ErrorLine INT,
            @ErrorNumber INT,
            @ErrorProcedure NVARCHAR(200),
            @ErrorMessage NVARCHAR(MAX);

        SELECT
            @ErrorState = ERROR_STATE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorLine = ERROR_LINE(),
            @ErrorNumber = ERROR_NUMBER(),
            @ErrorProcedure = ERROR_PROCEDURE(),
            @ErrorMessage = ERROR_MESSAGE();

        RAISERROR (
            'Error in PRO_GetEmailTemplateActual: %s (Procedure: %s, Line: %d)',
            @ErrorSeverity, @ErrorState,
            @ErrorMessage, @ErrorProcedure, @ErrorLine
        );
    END CATCH
END
