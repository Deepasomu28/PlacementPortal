using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class LogInfo
    {
        public string CodeLocation { get; set; } = "";
        public string TeamsHookUrl { get; set; } = "";
        public string Message { get; set; } = "";
        public string From { get; set; } = "";
        public LogType LogFor { get; set; }
        public string InputData { get; set; } = "";

        public string FilePath { get; set; } = "";

        public bool IsEnable { get; set; }
        public bool IsSendEmail { get; set; }
        public EmailInfo? EmailData { get; set; }
        public string ExceptionMessage { get; set; } = string.Empty;

        public string LogId { get; set; } = string.Empty;

        public bool IsLocal { get; set; }
        public void WriteErrorLog(Exception? exceptionDetail,bool sendNotification)
        {
            string contentPath = "";

            if (IsEnable)
            {
                if (!Directory.Exists(FilePath))
                {
                    Directory.CreateDirectory(FilePath);
                }

                LogId = Guid.NewGuid().ToString();

                StringBuilder logData = new StringBuilder();
                logData.Append("\r\n");
                logData.AppendLine("Logid - " + LogId);
                logData.AppendFormat("\r\nDate Time: {0}", DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"));
                logData.AppendFormat("\r\nModule Name: {0}", From);
                logData.AppendFormat("\r\nLog Message: {0}", Message);
                logData.AppendFormat("\r\nInput Details: {0}", InputData != "" ? InputData : "Not available");

                if (exceptionDetail != null)
                {
                    ExceptionMessage = exceptionDetail.Message;
                    ExceptionMessage += "\r\n Stack Trace - " + exceptionDetail.StackTrace;

                    if (exceptionDetail.InnerException != null)
                    {
                        ExceptionMessage += "\r\n Inner Exception - " + exceptionDetail.InnerException.Message;
                        ExceptionMessage += "\r\n Inner Stack Trace - " + exceptionDetail.InnerException.StackTrace;
                    }
                    logData.AppendFormat("\r\nException Details: {0}", ExceptionMessage);
                }
                else
                {
                    logData.AppendFormat("\r\nException Details: {0}", "No Exception");
                }

                logData.Append("\r\n");

                string currentDate = DateTime.Now.ToString("MM_dd_yyyy");

                if (LogFor == LogType.Error)
                {
                    contentPath = FilePath + "\\errorlog_" + currentDate + ".txt";
                }
                else if (LogFor == LogType.Server)
                {
                    contentPath = FilePath + "\\serverlog_" + currentDate + ".txt";
                }
                else if (LogFor == LogType.API)
                {
                    contentPath = FilePath + "\\apilog_" + currentDate + ".txt";
                }
                else if (LogFor == LogType.Trace)
                {
                    contentPath = FilePath + "\\tracelog_" + currentDate + ".txt";
                }

                try
                {
                    File.AppendAllText(contentPath, logData.ToString());
                }
                catch
                {
                    /* It requires to ignore because this block is capturing all the global exception and write the log.
                     * During this log if we throw then again it will be gone in loop. That's why we catch
                     */
                }

                if (!IsLocal && sendNotification)
                {
                    //Thread emailThread = new Thread(SendLogMail);
                    //emailThread.Start();

                    Thread emailThread = new Thread(SendTeamsNotification);
                    ExceptionMessage = logData.ToString();
                    emailThread.Start();
                }
            }
        }

        public void SendLogMail()
        {
            try
            {
                if (EmailData != null)
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    MailMessage MyMessage = new MailMessage();
                    MyMessage.From = new MailAddress(EmailData.SenderMail, EmailData.SenderName);
                    MyMessage.To.Add(EmailData.To);

                    if (EmailData.CC != "")
                        MyMessage.CC.Add(EmailData.CC);

                    MyMessage.Subject = EmailData.Subject;

                    MyMessage.IsBodyHtml = true;
                    MyMessage.BodyEncoding = System.Text.Encoding.UTF8;
                    MyMessage.Body = "Page Name: " + From + "<br/>Exception: " + ExceptionMessage + "<br/>Logid - " + LogId;

                    SmtpClient emailClient = new SmtpClient(EmailData.SmtpClient);
                    emailClient.UseDefaultCredentials = false;
                    emailClient.TargetName = "STARTTLS/smtp.office365.com";

                    if (EmailData.UserName != "")
                    {
                        emailClient.Credentials = new System.Net.NetworkCredential(EmailData.UserName, EmailData.Password);
                    }

                    ServicePointManager.ServerCertificateValidationCallback = new
                      RemoteCertificateValidationCallback
                     (
                    delegate { return true; }
                  );
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                    emailClient.EnableSsl = EmailData.IsSsl;
                    emailClient.Port = EmailData.PortNo;
                    emailClient.Send(MyMessage);
                }
            }
            catch (Exception ex)
            {
                /* This function is used to send an email for the log so this is not require to catch */
            }
        }

        public async void SendTeamsNotification()
        {
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), TeamsHookUrl))
                {
                    var teamsMessage = new TeamsRootInfo()
                    {
                        Context = "https://schema.org/extensions",
                        Type = "MessageCard",
                        ThemeColor = "0072C6",
                        Title = "!!!Exception - From " + CodeLocation + " !!!",
                        Text = ExceptionMessage
                    };

                    #region Approve buttons
                    //Adds approve button and its target
                    var approveAction = new PotentialAction
                    {
                        Type = "OpenUri",
                        Name = "Approve",
                    };

                    var approveTarget = new Target()
                    {
                        Os = "default",
                        Uri = "https://www.c-sharpcorner.com/articles/review.aspx"
                    };
                    //approveAction.Targets.Add(approveTarget);
                    //teamsMessage.PotentialAction.Add(approveAction);

                    //Adds review button and its target
                    var reviewAction = new PotentialAction
                    {
                        Type = "OpenUri",
                        Name = "Review"
                    };
                    var reviewTarget = new Target()
                    {
                        Os = "default",
                        Uri = "https://www.c-sharpcorner.com/authors/dashboard.aspx"
                    };
                    //reviewAction.Targets.Add(reviewTarget);
                    //teamsMessage.PotentialAction.Add(reviewAction);
                    #endregion

                    var teamsPayload = JsonConvert.SerializeObject(teamsMessage);
                    request.Content = new StringContent(teamsPayload, Encoding.UTF8, "application/json");
                     var response = await httpClient.SendAsync(request);
                }

            }
        }
    }
}
