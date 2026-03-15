using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IStockInterface
    {
        Task<ResultInfo> GetStockList(FilterParamInfo model);
        Task<ResultInfo> UpdateStock(StockInfo model);
        Task<ResultInfo> DeleteStock(StockInfo model);
        Task<ResultInfo> GetStockDetail(StockInfo model);
        Task<ResultInfo> GetAllStocks(StockInfo model);
    }
}