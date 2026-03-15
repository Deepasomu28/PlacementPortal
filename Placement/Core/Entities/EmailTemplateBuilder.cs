using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Core.Entities
{
    public class EmailTemplateBuilder : Common
    {
        public Dictionary<string, string> Data { get; set; }

        #region Methods
        private string ReplaceEmailTags(string tag)
        {
            string returnValue = string.Empty;
            tag = tag.Trim();
            try
            {
                returnValue = Data[tag];
            }
            catch (Exception ex)
            {
                returnValue = "";

                #region Exception handling
                logData.From = "BusinessLayer_EmailTemplateBuilder_ReplaceEmailTags";
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
                #endregion
            }
            return returnValue;
        }

        public string BuildMessageBody(TextReader streamToRead, bool isHtml)
        {
            StringBuilder body = new StringBuilder();
            StringBuilder nextTag = new StringBuilder();
            bool inTag = false;
            char nextCharacter;
            char tagStart = '$';

            while (streamToRead.Peek() >= 0)
            {
                nextCharacter = Convert.ToChar(streamToRead.Peek());
                if (nextCharacter.Equals(tagStart)) inTag = !inTag;

                if (inTag)
                {
                    nextTag.Append(Convert.ToChar(streamToRead.Read()));
                    if (nextTag.Length >= 50)
                    {
                        body.Append(nextTag.ToString());
                        nextTag.Length = 0;
                        inTag = false;
                    }
                }
                else if (nextTag.Length > 0)
                {
                    if (nextCharacter.Equals(tagStart)) nextTag.Append(Convert.ToChar(streamToRead.Read()));
                    body.Append(ReplaceEmailTags(nextTag.ToString()));
                    nextTag.Length = 0;
                }
                else
                {
                    body.Append(Convert.ToChar(streamToRead.Read()));
                }
            }

            return body.ToString();
        }
        public bool SendEmail(EmailInfo EmailConfig, string TemplatePath)
        {
            bool issent = false;
            string body = string.Empty;
            try
            {
                if (TemplatePath != "")
                {
                    using (StreamReader template = new StreamReader(TemplatePath))
                    {
                        body = BuildMessageBody(template, false);
                        template.Close();
                    }
                }
                else
                {
                    body = EmailConfig.EmailContent;
                }

                MailMessage MyMessage = new MailMessage();

                MyMessage.From = new MailAddress(EmailConfig.SenderMail, EmailConfig.SenderName);
                if (EmailConfig.To != "")
                {
                    if (EmailConfig.IsTestMode)
                        MyMessage.To.Add(EmailConfig.TestToMail);
                    else
                    {
                        if (EmailConfig.To.Contains(";"))
                        {
                            string[] arr = EmailConfig.To.Split(';');
                            foreach (string s in arr)
                            {
                                MyMessage.To.Add(new MailAddress(s));
                            }
                        }
                        else
                        {
                            MyMessage.To.Add(new MailAddress(EmailConfig.To));
                        }
                    }

                    if (EmailConfig.CC != null && EmailConfig.CC != "")
                    { 
                        MyMessage.Bcc.Add(EmailConfig.CC);
                    }

                    MyMessage.Subject = EmailConfig.Subject;
                    MyMessage.IsBodyHtml = true;
                    MyMessage.BodyEncoding = System.Text.Encoding.UTF8;
                    MyMessage.Body = body;

                    SmtpClient emailClient = new SmtpClient(EmailConfig.SmtpClient);
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    emailClient.Credentials = new System.Net.NetworkCredential(EmailConfig.UserName, EmailConfig.Password);
                    emailClient.Port = EmailConfig.PortNo;
                    emailClient.EnableSsl = EmailConfig.IsSsl;
                    emailClient.Send(MyMessage);
                    issent = true;
                }
            }
            catch (Exception ex)
            {
                issent = false;

                #region Exception handling
                logData.From = "BusinessLayer_EmailTemplateBuilder_SendEmail";
                logData.LogFor = LogType.Error;
                logData.IsSendEmail = true;
                logData.WriteErrorLog(ex, true);
                #endregion
            }
            return issent;
        }

        public bool SendEmailByTemplateData(EmailInfo EmailConfig, string templateData)
        {
            bool issent = false;
            string body = string.Empty;
            try
            {
                if (templateData != "")
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes(templateData);
                    MemoryStream stream = new MemoryStream(byteArray);

                    using (StreamReader template = new StreamReader(stream))
                    {
                        body = BuildMessageBody(template,true);
                        template.Close();
                    }

                    byteArray = Encoding.ASCII.GetBytes(EmailConfig.Subject);
                    stream = new MemoryStream(byteArray);

                    using (StreamReader template = new StreamReader(stream))
                    {
                        EmailConfig.Subject = BuildMessageBody(template, false);
                        template.Close();
                    }
                }
                else
                {
                    body = EmailConfig.EmailContent;
                }

                MailMessage MyMessage = new MailMessage();

                MyMessage.From = new MailAddress(EmailConfig.SenderMail, EmailConfig.SenderName);
                if (EmailConfig.To != "")
                {
                    if (EmailConfig.IsTestMode)
                        MyMessage.To.Add(EmailConfig.TestToMail);
                    else
                        MyMessage.To.Add(EmailConfig.To);

                    if (EmailConfig.CC != null && EmailConfig.CC != "")
                    {
                        MyMessage.Bcc.Add(EmailConfig.CC);
                    }

                    MyMessage.Subject = EmailConfig.Subject;
                    MyMessage.IsBodyHtml = true;
                    MyMessage.BodyEncoding = System.Text.Encoding.UTF8;
                    MyMessage.Body = body;

                    SmtpClient emailClient = new SmtpClient(EmailConfig.SmtpClient);
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    emailClient.Credentials = new System.Net.NetworkCredential(EmailConfig.UserName, EmailConfig.Password);
                    emailClient.Port = EmailConfig.PortNo;
                    emailClient.EnableSsl = EmailConfig.IsSsl;
                    emailClient.Send(MyMessage);
                    issent = true;
                }
            }
            catch (Exception ex)
            {
                issent = false;

                #region Exception handling
                logData.From = "BusinessLayer_EmailTemplateBuilder_SendEmail";
                logData.LogFor = LogType.Error;
                logData.IsSendEmail = true;
                logData.WriteErrorLog(ex, true);
                #endregion
            }
            return issent;
        }
        public void SendMultipleEmail(EmailInfo EmailConfig, string TemplatePath)
        {
            string body = string.Empty;
            try
            {
                using (StreamReader template = new StreamReader(TemplatePath))
                {
                    body = BuildMessageBody(template, false);
                    template.Close();
                }

                MailMessage MyMessage = new MailMessage();

                MyMessage.From = new MailAddress(EmailConfig.SenderMail, EmailConfig.SenderName);
                if (EmailConfig.To != "")
                {
                    if (EmailConfig.IsTestMode)
                        MyMessage.To.Add(EmailConfig.TestToMail);
                    else
                    {
                        string[] emailData = EmailConfig.To.Split(',');
                        foreach (string emailValue in emailData)
                        {
                            if (emailValue != "")
                            {
                                MyMessage.To.Add(emailValue);
                            }
                        }
                    }

                    MyMessage.Subject = EmailConfig.Subject;
                    MyMessage.IsBodyHtml = true;
                    MyMessage.BodyEncoding = System.Text.Encoding.UTF8;
                    MyMessage.Body = body;

                    SmtpClient emailClient = new SmtpClient(EmailConfig.SmtpClient);
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    emailClient.Credentials = new System.Net.NetworkCredential(EmailConfig.UserName, EmailConfig.Password);
                    emailClient.Port = EmailConfig.PortNo;
                    emailClient.EnableSsl = EmailConfig.IsSsl;
                    emailClient.Send(MyMessage);
                }
            }
            catch (Exception ex)
            {
                #region Exception handling
                logData.From = "BusinessLayer_EmailTemplateBuilder_SendMultipleEmail";
                logData.IsSendEmail = true;
                logData.LogFor = LogType.Error;
                logData.WriteErrorLog(ex, true);
                #endregion
            }
        }

        public string ReadTemplateContent(string templateData)
        {
            string body = string.Empty;
            try
            {
                if (templateData != "")
                {
                    byte[] byteArray = Encoding.ASCII.GetBytes(templateData);
                    MemoryStream stream = new MemoryStream(byteArray);

                    using (StreamReader template = new StreamReader(stream))
                    {
                        body = BuildMessageBody(template, true);
                        template.Close();
                    }
                }
            }
            catch (Exception)
            {

            }

            return body;
        }
        #endregion
    }
}
