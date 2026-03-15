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
    public class ProductService : IProductInterface
    {
        private readonly ProductRepository _repo;

        public ProductService(ProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetProductList(FilterParamInfo model)
        {
            return await _repo.GetProductList(model);
        }
        public async Task<ResultInfo> UpdateProduct(ProductInfo model)
        {
            return await _repo.UpdateProduct(model);
        }
        public async Task<ResultInfo> DeleteProduct(ProductInfo model)
        {
            return await _repo.DeleteProduct(model);
        }
        public async Task<ResultInfo> GetProductDetail(ProductInfo model)
        {
            return await _repo.GetProductDetail(model);
        }
    }
}
