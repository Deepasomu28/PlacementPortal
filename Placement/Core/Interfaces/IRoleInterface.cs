using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IRoleInterface
    {
        Task<ResultInfo> GetAllRoles(RoleInfo model);
        Task<ResultInfo> GetList(FilterParamInfo model);
        Task<ResultInfo> Update(RoleInfo model);
        Task<ResultInfo> Delete(RoleInfo model);
        Task<ResultInfo> GetDetail(RoleInfo model);
    }
}
