using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class FilterParamInfo:Common
    {
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int RowNumber { get; set; }

        public List<Dictionary<string, string>> SearchOptions { get; set; }
        public object ItemList { get; set; }
        public string Token { get; set; }
        public string SearchKey { get; set; }
        public string Flag { get; set; }
        public string type { get; set; }
        public string Filter { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public Int64 UserId { get; set; }
        public Int64 Id { get; set; }
        public List<RoleInfo> RoleList { get; set; }
        public Int64 PharmacyId { get; set; }
        public Int64 AgencyId { get; set; }
        public Int64 ProductId { get; set; }
        public List<ProductInfo> ProductList { get; set; }
        public Int64 OrderId { get; set; }
        public string UserType { get; set; }



    }
}

