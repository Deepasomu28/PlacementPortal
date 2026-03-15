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
    public class RoleService : IRoleInterface
    {
        private readonly RoleRepository _repo;

        public RoleService(RoleRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetAllRoles(RoleInfo model)
        {
            return await _repo.GetAllRoles(model);
        }
        public async Task<ResultInfo> GetList(FilterParamInfo model)
        {
            return await _repo.GetList(model);
        }
        public async Task<ResultInfo> Update(RoleInfo model)
        {
            return await _repo.Update(model);
        }
        public async Task<ResultInfo> Delete(RoleInfo model)
        {
            return await _repo.Delete(model);
        }
        public async Task<ResultInfo> GetDetail(RoleInfo model)
        {
            return await _repo.GetDetail(model);
        }
    }
}
