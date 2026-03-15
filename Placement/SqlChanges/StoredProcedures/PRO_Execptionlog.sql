
GO  
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP  PROCEDURE IF EXISTS  [dbo].[PRO_Execptionlog]	
GO
/*

*/

CREATE OR ALTER PROCEDURE [dbo].[PRO_Execptionlog]  
(  
    @ErrorState INT ,  
    @ErrorSeverity INT ,  
    @ErrorLine INT ,  
    @ErrorNumber INT ,  
    @ErrorProcedure NVARCHAR(200) ,  
    @ErrorMessage NVARCHAR(MAX),  
    @CreatedBy BIGINT,  
    @CreatedOn DATETIME = NULL,  
    @InputData NVARCHAR(MAX) = null 
)  
AS  
BEGIN  
  SET NOCOUNT ON
		INSERT INTO dbo.ExceptionLog  
        (  
            ErrorState, ErrorSeverity, ErrorLine, ErrorNumber,  
            ErrorProcedure, ErrorMessage, CreatedBy, CreatedOn,  
            input_data    
        )  
        SELECT  @ErrorState, @ErrorSeverity, @ErrorLine, @ErrorNumber,  
                @ErrorProcedure, @ErrorMessage, @CreatedBy, @CreatedOn,  
                @InputData;  
END  