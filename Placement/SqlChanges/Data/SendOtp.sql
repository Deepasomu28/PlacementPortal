
DECLARE @TemplateName VARCHAR(500) = 'SendOtp';
DECLARE @TemplateSubject VARCHAR(500) = 'Your OTP Code for Verification';

-- Remove existing template (if any)
DELETE FROM EmailTemplate WHERE type = @TemplateName;

-- Insert OTP email template
INSERT INTO EmailTemplate (type, subject, body, Fields)
SELECT  
    @TemplateName,
    @TemplateSubject,
    '<tr>
        <td style="text-align: center; padding: 0px 20px;">
            <h1 style="margin-left: 200px; padding-bottom: 25px; text-transform: uppercase;">
                OTP VERIFICATION
            </h1>
        </td>
    </tr>
    <tr>
        <td style="text-align: left; padding: 20px 20px;">
            <p style="line-height: 1.7em; font-size: 15px;">
                Dear <b>$Name$</b>,
            </p>
            <p style="line-height: 1.7em; font-size: 15px;">
                Your One-Time Password (OTP) for verification is: 
                <b style="font-size: 20px;">$OTP$</b><br/>
                This OTP is valid for the next <b>5 minutes</b>.
            </p>
            <p style="line-height: 1.7em; font-size: 15px;">
                If you did not request this OTP, please ignore this email.
            </p>
           
        </td>
    </tr>',
'{
  "tables": [
    {
      "name": "UserOTP",
      "columns": [
        { "name": "OTP", "key": "$OTP$" }
      ]
    },
    {
      "name": "UserProfile",
      "columns": [
        { "name": "ToFullName", "key": "$Name$" }
      ]
    }
  ]
}
';

