

DECLARE @TemplateName VARCHAR(500) = 'EmailFooter'
DECLARE @TemplateSubject VARCHAR(500) = 'EmailFooter'

DELETE FROM EmailTemplate WHERE type = @TemplateName
INSERT INTO EmailTemplate (type,subject,body,Fields)
SELECT  @TemplateName , @TemplateSubject ,'<p style="line-height: 1.7em; font-size: 15px;"><strong>Sincerely</strong>, <br /> PharmaPort Support</p>
<p style="line-height: 1.7em; font-size: 15px;"><strong> PharmaPort LLC &copy; 2025</strong></p>',
'{}'