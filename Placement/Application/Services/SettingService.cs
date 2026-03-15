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
    public class SettingService : ISettingInterface
    {
        private readonly SettingRepository _repo;

        public SettingService(SettingRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> UpdateSetting(SettingInfo model)
        {
            return await _repo.UpdateSetting(model);
        }
        public async Task<ResultInfo> GetSettingDetail(SettingInfo model)
        {
            return await _repo.GetSettingDetail(model);
        }
        public async Task<ResultInfo> GetSettingDetailById(SettingInfo model)
        {
            return await _repo.GetSettingDetailById(model);
        }

    }
}
