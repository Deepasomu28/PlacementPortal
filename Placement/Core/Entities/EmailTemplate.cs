using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class EmailTemplate : Common
    {
        public bool? IsActive { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public Int64 UserId { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }
        public string Name { get; set; }
        public string Data { get; set; }
        public string Fields { get; set; }
        public string Type { get; set; }

        public Dictionary<string, string> GetTemplateData()
        {
            Dictionary<string, string> dataList = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(Data))
            {
                List<JObject> keyData = JsonConvert.DeserializeObject<List<JObject>>(Data);
                foreach (JObject item in keyData)
                {
                    foreach (KeyValuePair<string, JToken> keyValuePair in item)
                    {
                        dataList.Add(keyValuePair.Key, keyValuePair.Value.ToString());
                    }
                }
            }

            return dataList;
        }

        public List<Dictionary<string, string>> GetMutipleTemplateData()
        {
            List<Dictionary<string, string>> dataList1 = new List<Dictionary<string, string>>();
            if (!string.IsNullOrEmpty(Data))
            {
                List<JObject> keyData = JsonConvert.DeserializeObject<List<JObject>>(Data);
                foreach (JObject item in keyData)
                {
                    Dictionary<string, string> dataList = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, JToken> keyValuePair in item)
                    {
                        dataList.Add(keyValuePair.Key, keyValuePair.Value.ToString());
                    }
                    dataList1.Add(dataList);
                }
            }

            return dataList1;
        }

    }
}
