using Core.Models;
using Dapper;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    abstract public class Common
    {

        public Int64 Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public string? ModifiedOn { get; set; }
        public string? Flag { get; set; }

        public LogInfo? logData { get; set; }

		public EmailInfo LogEmailData = new EmailInfo();
		public EmailInfo? EmailData { get; set; }
        
        public ResultInfo? Result { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public string EncryptedId { get; set; }
        public string MetaDataJson { get; set; }
        public Int32 TotalCount { get; set; }

        public Int64 UserId { get; set; }
        public string AuthToken { get; set; }

    }
}
