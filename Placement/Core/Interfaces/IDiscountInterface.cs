using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IDiscountInterface
    {
        Task<ResultInfo> GetDiscountList(FilterParamInfo model);
        Task<ResultInfo> UpdateDiscount(DiscountInfo model);
        Task<ResultInfo> DeleteDiscount(DiscountInfo model);
        Task<ResultInfo> GetDiscountDetail(DiscountInfo model);
        Task<ResultInfo> GetProductsList(DiscountForProductsInfo model);
    }
}
