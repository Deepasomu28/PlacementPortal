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
    public class OrderService : IOrderInterface
    {
        private readonly OrderRepository _repo;

        public OrderService(OrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetOrderList(FilterParamInfo model)
        {
            return await _repo.GetOrderList(model);
        }
        public async Task<ResultInfo> UpdateOrder(OrderInfo model)
        {
            return await _repo.UpdateOrder(model);
        }
        public async Task<ResultInfo> DeleteOrder(OrderInfo model)
        {
            return await _repo.DeleteOrder(model);
        }
        public async Task<ResultInfo> GetOrderDetail(OrderInfo model)
        {
            return await _repo.GetOrderDetail(model);
        }
    }
}