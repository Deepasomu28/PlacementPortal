using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface INotificationInterface
    {
        Task<ResultInfo> GetNotificationList(FilterParamInfo model);
        Task<ResultInfo> UpdateNotification(NotificationInfo model);
        Task<ResultInfo> GetNotifyList(NotificationInfo model);

    }
}