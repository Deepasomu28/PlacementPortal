
DECLARE @TemplateName VARCHAR(500) = 'EmailHeader'
DECLARE @TemplateSubject VARCHAR(500) = 'EmailHeader'

DELETE FROM EmailTemplate WHERE type = @TemplateName
INSERT INTO EmailTemplate (type,subject,body,Fields)
SELECT  @TemplateName , @TemplateSubject ,'<div><img style="display: block; margin: auto; padding-bottom: 25px; width: 100px;" src="$Logo$" /></div>',
'{}'