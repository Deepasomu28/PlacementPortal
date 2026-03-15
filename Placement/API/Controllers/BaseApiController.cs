using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;

namespace API.Controllers
{
    public class BaseApiController : ControllerBase
    {
        protected bool IsAPIResponseEncrypt;
        public BaseApiController(IConfiguration configData)
        {
            IsAPIResponseEncrypt = Conversion.ToBool(configData["IsAPIResponseEncrypt"]);
        }

        [NonAction]
        protected ActionResult CreateAPIResponse(ResultInfo result)
        {
            ActionResult resultData = BadRequest(result);
            if (IsAPIResponseEncrypt)
            {
                if (result.Data != null)
                {
                    string serializeData = JsonConvert.SerializeObject(result.Data);
                    result.EncryptedData = EncryptionDecryptionInfo.EncryptString(serializeData);
                    result.Data = null;
                }
                else
                {
                    result.EncryptedData = "";
                }
            }
            else
            {
                result.EncryptedData = "";
            }
            

            switch (result.StatusCode)
            {
                case HttpStatusCode.OK:
                    resultData = Ok(result);
                    break;
                case HttpStatusCode.Unauthorized:
                    resultData = Unauthorized(result);
                    break;
            }

            return resultData;
        }

        [NonAction]
        protected string GetAuthToken(HttpContext context)
        {
            string token = "";

            if (context.Request.Headers != null && context.Request.Headers.ContainsKey("Authorization"))
            {
                token = Convert.ToString(context.Request.Headers["Authorization"]).Replace("Bearer ", "");
            }
            return token;
        }

        [NonAction]
        protected string GetHostName(HttpContext context)
        {
            string hostName = "";

            if (context.Request.Headers != null && context.Request.Headers.ContainsKey("HostName"))
            {
                hostName = Convert.ToString(context.Request.Headers["HostName"]);
            }
            return hostName;
        }

        [NonAction]
        protected void SendEmail(EmailTemplateBuilder builder, Dictionary<string, string> emailInfo,
           EmailInfo emailData)
        {
            if (emailInfo != null && emailInfo.Count > 0)
            {
                Task.Run(() =>
                {

                    string Body = "";
                    string To = "";
                    string Subject = "";

                    builder.Data = emailInfo;


                    if (builder.Data.ContainsKey("Body"))
                    {
                        Body = builder.Data["Body"];
                    }

                    if (builder.Data.ContainsKey("ToEmail"))
                    {
                        To = builder.Data["ToEmail"];
                    }
                    if (builder.Data.ContainsKey("Subject"))
                    {
                        Subject = builder.Data["Subject"];
                    }
                    if (builder.Data.ContainsKey("MetaData"))
                    {
                        JObject jsonContent = JObject.Parse(builder.Data["MetaData"]);
                        JObject jsonObject = JObject.Parse(jsonContent["Logo"].ToString());
                        string logoName = jsonObject["UniqueFileName"].ToString();
                        builder.Data["$Logo$"] = logoName;
                    }

                    emailData.To = To;
                    emailData.Subject = Subject;
                    builder.SendEmailByTemplateData(emailData, Body);

                });
            }
        }

        [NonAction]
        protected void SendMultipleEmail(EmailTemplateBuilder builder, List<Dictionary<string, string>> emailInfo,
          EmailInfo emailData)
        {
            if (emailInfo != null && emailInfo.Count > 0)
            {
                Task.Run(() =>
                {
                    for (int i = 0; emailInfo.Count > i; i++)
                    {

                        string Body = "";
                        string To = "";
                        string Subject = "";

                        builder.Data = emailInfo[i];

                        if (builder.Data.ContainsKey("Body"))
                        {
                            Body = builder.Data["Body"];
                        }

                        if (builder.Data.ContainsKey("ToEmail"))
                        {
                            To = builder.Data["ToEmail"];
                        }
                        if (builder.Data.ContainsKey("Subject"))
                        {
                            Subject = builder.Data["Subject"];
                        }
                        if (builder.Data.ContainsKey("MetaData"))
                        {
                            JObject jsonContent = JObject.Parse(builder.Data["MetaData"]);
                            JObject jsonObject = JObject.Parse(jsonContent["Logo"].ToString());
                            string logoName = jsonObject["UniqueFileName"].ToString();
                            builder.Data["$Logo$"] = logoName;
                        }

                        emailData.To = To;
                        emailData.Subject = Subject;
                        builder.SendEmailByTemplateData(emailData, Body);
                    }
                });
            }
        }


        [NonAction]
        protected string GetTemplateContent(EmailTemplateBuilder builder, List<Dictionary<string, string>> emailInfo, string JobId, string CandidateId)
        {
            if (emailInfo.Count > 0)
            {
                string Body = "";

                for (int i = 0; emailInfo.Count > i; i++)
                {
                    builder.Data = emailInfo[i];

                    if (builder.Data.ContainsKey("$ConfirmLink$"))
                    {
                        if (CandidateId != "" && JobId != "")
                        {
                            builder.Data["$ConfirmLink$"] = builder.Data["$Websiteurl$"] + builder.Data["$ConfirmLink$"] + "encryptedId=" + CandidateId + "&jobid=" + JobId;
                        }
                        else
                        {
                            builder.Data["$ConfirmLink$"] = builder.Data["$Websiteurl$"] + builder.Data["$ConfirmLink$"];
                        }
                    }

                    if (builder.Data.ContainsKey("Body"))
                    {
                        Body = builder.Data["Body"];
                    }

                    if (builder.Data.ContainsKey("MetaData"))
                    {
                        JObject jsonContent = JObject.Parse(builder.Data["MetaData"]);
                        JObject jsonObject = JObject.Parse(jsonContent["Logo"].ToString());
                        string logoName = jsonObject["UniqueFileName"].ToString();
                        builder.Data["$Logo$"] = logoName;
                    }

                    Body = builder.ReadTemplateContent(Body);
                    return Body;
                }
            }

            return "";
        }
    }
}
