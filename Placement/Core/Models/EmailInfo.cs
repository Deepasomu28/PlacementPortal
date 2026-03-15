using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class EmailInfo
    {
        public string SenderMail { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public string CC { get; set; } = string.Empty;
        public string BCC { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string SmtpClient { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsSsl { get; set; }
        public int PortNo { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public bool IsTestMode { get; set; }
        public bool IsEnable { get; set; }
        public string TestToMail { get; set; } = string.Empty;
        public string EmailContent { get; set; } = string.Empty;

        public Dictionary<string,string> KeyData { get; set; }
        public List<Dictionary<string,string>> MutipleKeyData { get; set; }

        public string SiteUrl { get; set; }
        public string CompanyName { get; set; }
    }
}
