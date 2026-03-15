using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IOrderInterface
    {
        Task<ResultInfo> GetOrderList(FilterParamInfo model);
        Task<ResultInfo> UpdateOrder(OrderInfo model);
        Task<ResultInfo> DeleteOrder(OrderInfo model);
        Task<ResultInfo> GetOrderDetail(OrderInfo model);
    }
}