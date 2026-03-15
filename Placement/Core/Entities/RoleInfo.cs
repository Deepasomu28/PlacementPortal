using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class RoleInfo:Common
    {
        public string Description { get; set; }
        public string Name { get; set; }
        public string ModuleId { get; set; }
       // public Int64 ModuleId { get; set; }
        public string Status { get; set; }
        public string PermissionsJson { get; set; }
        public List<PermissionModule> Permissions { get; set; }
        public List<ModuleInfo> ModuleList { get; set; }
        public Int64 RoleId { get; set; }
    }
}
