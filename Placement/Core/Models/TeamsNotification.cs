using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Target
    {
        [JsonProperty("os")]
        public string Os
        {
            get;
            set;
        }
        [JsonProperty("uri")]
        public string Uri
        {
            get;
            set;
        }
    }

    public class PotentialAction
    {
        public PotentialAction()
        {
            Targets = new List<Target>();
        }
        [JsonProperty("@type")]
        public string Type
        {
            get;
            set;
        }
        [JsonProperty("name")]
        public string Name
        {
            get;
            set;
        }
        [JsonProperty("targets")]
        public List<Target> Targets
        {
            get;
            set;
        }
    }

    public class TeamsRootInfo
    {
        public TeamsRootInfo()
        {
            PotentialAction = new List<PotentialAction>();
        }
        [JsonProperty("@context")]
        public string Context
        {
            get;
            set;
        }
        [JsonProperty("@type")]
        public string Type
        {
            get;
            set;
        }
        [JsonProperty("themeColor")]
        public string ThemeColor
        {
            get;
            set;
        }
        [JsonProperty("summary")]
        public string Summary
        {
            get;
            set;
        }
        [JsonProperty("title")]
        public string Title
        {
            get;
            set;
        }
        [JsonProperty("text")]
        public string Text
        {
            get;
            set;
        }
        [JsonProperty("potentialAction")]
        public List<PotentialAction> PotentialAction
        {
            get;
            set;
        }
    }
}
