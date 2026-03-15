
GO
DROP TABLE IF EXISTS AccessToken
GO

CREATE TABLE AccessToken
(
	Id bigint identity primary key,
	Token VARCHAR(1000),
	CreatedOn DATETIME
)

--truncate table AccessToken
GO
DROP TABLE IF EXISTS SiteSettings
GO
CREATE TABLE SiteSettings
(
	SiteUrl VARCHAR(500)
)

GO
DROP TABLE IF EXISTS [dbo].ExceptionLog;
GO

CREATE TABLE dbo.ExceptionLog (
    Id bigint identity primary key,
	ErrorState INT,
	ErrorSeverity INT,
	ErrorLine INT,
	ErrorNumber INT,
	ErrorProcedure VARCHAR(400),
	ErrorMessage VARCHAR(MAX),
	CreatedOn DATETIME,
	CreatedBy  BIGINT,
	input_data VARCHAR(MAX)
) 
GO
DROP TABLE IF EXISTS EmailConfiguration
GO

CREATE TABLE dbo.EmailConfiguration (
    IsEmail BIT ,
	UserName VARCHAR(512) NOT NULL,
	PassWord  VARCHAR(512) NOT NULL,
	SenderName VARCHAR(512) NOT NULL,
	SenderMail VARCHAR(512) NOT NULL,
	SmtpClient VARCHAR(50),
	PortNo INT NOT NULL,
	IsSSL BIT,
	TestToMail VARCHAR(512) NOT NULL,
	CreatedOn DATETIME,
	CreatedBy  BIGINT,
	ModifiedOn DATETIME,
	ModifiedBy  BIGINT
) 
GO
INSERT INTO  dbo.EmailConfiguration (IsEmail,UserName,	PassWord,	SenderName,	SenderMail,	SmtpClient,	PortNo,	IsSSL,	TestToMail)	
SELECT 1,	'info@vindhaisoftwaresolutions.com','ccdpgmxpkmrbmtgb','Support','info@vindhaisoftwaresolutions.com','smtp.office365.com',	587,	1,	'vmdamodharan@vindhaisoftwaresolutions.com';
GO
INSERT INTO SiteSettings
SELECT 'http://localhost:7206'

Go