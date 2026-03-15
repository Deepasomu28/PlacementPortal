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
    public class SupplierService : ISupplierInterface
    {
        private readonly SupplierRepository _repo;

        public SupplierService(SupplierRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetSupplierList(FilterParamInfo model)
        {
            return await _repo.GetSupplierList(model);
        }
        public async Task<ResultInfo> UpdateSupplier(SupplierInfo model)
        {
            return await _repo.UpdateSupplier(model);
        }
        public async Task<ResultInfo> DeleteSupplier(SupplierInfo model)
        {
            return await _repo.DeleteSupplier(model);
        }
        public async Task<ResultInfo> GetSupplierDetail(SupplierInfo model)
        {
            return await _repo.GetSupplierDetail(model);
        }
    }
}
