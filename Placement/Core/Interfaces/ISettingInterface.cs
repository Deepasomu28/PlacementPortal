using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface ISettingInterface
    {
        Task<ResultInfo> UpdateSetting(SettingInfo model);
        Task<ResultInfo> GetSettingDetail(SettingInfo model);
        Task<ResultInfo> GetSettingDetailById(SettingInfo model);

    }
}
