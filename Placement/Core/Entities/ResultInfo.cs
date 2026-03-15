using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Core.Entities
{
    public class ResultInfo
    {
        public HttpStatusCode StatusCode { get; set; }
        public ResultStatus Status { get; set; }
        public object? Data { get; set; }
        public string EncryptedData { get; set; }
        public string DisplayMessage { get; set; } = "";
        public string Message { get; set; } = "";
        public string Token { get; set; }
        public int TotalCount { get; set; }


        public List<EmailTemplate> emailTemplateList { get; set; }
        public EmailInfo EmailData { get; set; }
    }
}
