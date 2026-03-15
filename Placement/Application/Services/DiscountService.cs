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
    public class DiscountService : IDiscountInterface
    {
        private readonly DiscountRepository _repo;

        public DiscountService(DiscountRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetDiscountList(FilterParamInfo model)
        {
            return await _repo.GetDiscountList(model);
        }
        public async Task<ResultInfo> UpdateDiscount(DiscountInfo model)
        {
            return await _repo.UpdateDiscount(model);
        }
        public async Task<ResultInfo> DeleteDiscount(DiscountInfo model)
        {
            return await _repo.DeleteDiscount(model);
        }
        public async Task<ResultInfo> GetDiscountDetail(DiscountInfo model)
        {
            return await _repo.GetDiscountDetail(model);
        }
        public async Task<ResultInfo> GetProductsList(DiscountForProductsInfo model)
        {
            return await _repo.GetProductsList(model);
        }
        
    }
}

