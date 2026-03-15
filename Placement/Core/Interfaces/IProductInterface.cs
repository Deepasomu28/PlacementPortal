using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IProductInterface
    {
        Task<ResultInfo> GetProductList(FilterParamInfo model);
        Task<ResultInfo> UpdateProduct(ProductInfo model);
        Task<ResultInfo> DeleteProduct(ProductInfo model);
        Task<ResultInfo> GetProductDetail(ProductInfo model);
    }
}
