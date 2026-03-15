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
    public class NotificationService : INotificationInterface
    {
        private readonly NotificationRepository _repo;

        public NotificationService(NotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultInfo> GetNotificationList(FilterParamInfo model)
        {
            return await _repo.GetNotificationList(model);
        }
        public async Task<ResultInfo> UpdateNotification(NotificationInfo model)
        {
            return await _repo.UpdateNotification(model);
        }
        public async Task<ResultInfo> GetNotifyList(NotificationInfo model)
        {
            return await _repo.GetNotifyList(model);
        }

    }
}