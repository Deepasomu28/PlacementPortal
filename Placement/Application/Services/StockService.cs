using Core.Entities;
using Core.Interfaces;
using InfraStructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class StockService : IStockInterface
    {
        private readonly StockRepository _repo;

        public StockService(StockRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetStockList(FilterParamInfo model)
        {
            return await _repo.GetStockList(model);
        }
        public async Task<ResultInfo> UpdateStock(StockInfo model)
        {
            return await _repo.UpdateStock(model);
        }
        public async Task<ResultInfo> DeleteStock(StockInfo model)
        {
            return await _repo.DeleteStock(model);
        }
        public async Task<ResultInfo> GetStockDetail(StockInfo model)
        {
            return await _repo.GetStockDetail(model);
        }
        public async Task<ResultInfo> GetAllStocks(StockInfo model)
        {
            return await _repo.GetAllStocks(model);
        }
    }
}
