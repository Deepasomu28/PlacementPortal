using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ISupplierInterface
    {
        Task<ResultInfo> GetSupplierList(FilterParamInfo model);
        Task<ResultInfo> UpdateSupplier(SupplierInfo model);
        Task<ResultInfo> DeleteSupplier(SupplierInfo model);
        Task<ResultInfo> GetSupplierDetail(SupplierInfo model);
    }
}