using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class MonthlySalesInfo : Common
    {
        public string MonthName { get; set; }
        public decimal TotalSales { get; set; }
    }
}
