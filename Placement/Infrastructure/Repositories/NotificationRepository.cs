using Core.Entities;
using Core.Interfaces;
using Core.Models;
using Dapper;
using InfraStructure.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace InfraStructure.Repositories
{
    public class NotificationRepository : INotificationInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public NotificationInfo notificationData;

        public NotificationRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GetNotificationList(FilterParamInfo model)
        {
            List<NotificationInfo> NotificationList = new List<NotificationInfo>();
            spResult = new ResultInfo();

            try
            {
                FilterParamInfo data = new FilterParamInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.Token);
                    inputParams.Add("@SearchKey", model.SearchKey);
                    inputParams.Add("@SortBy", model.SortBy);
                    inputParams.Add("@SortOrder", model.SortOrder);
                    inputParams.Add("@Filter", model.Filter);
                    inputParams.Add("@PageNo", model.PageNo);
                    inputParams.Add("@PageSize", model.PageSize);
                    inputParams.Add("@UserId", model.UserId);
                    inputParams.Add("@UserType", model.UserType);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetNotificationList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        NotificationList = resultData.Read<NotificationInfo>().ToList();
                        if (data.TotalCount == 0 && NotificationList.Count >= 1)
                        {
                            data.TotalCount = NotificationList[0].TotalCount;
                        }

                        spResult.Data = NotificationList;
                        spResult.TotalCount = data.TotalCount;
                    }

                    conn?.Close();
                }


            }

            catch (Exception ex)
            {
                spResult.Status = ResultStatus.Exception;
                spResult.DisplayMessage = "There was an exception. Please try again later.";
                spResult.Message = ex.Message;
            }

            return spResult;
        }

        public async Task<ResultInfo> UpdateNotification(NotificationInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateNotification", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();

                    conn?.Close();
                }
            }
            catch (Exception ex)
            {
                spResult.Status = ResultStatus.Exception;
                spResult.DisplayMessage = "There are some exception please try later";
                spResult.Message = ex.Message;
            }

            return spResult;
        }
        public async Task<ResultInfo> GetNotifyList(NotificationInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetNotifyList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<NotificationInfo>().ToList();
                    }

                    conn?.Close();
                }
            }
            catch (Exception ex)
            {
                spResult.Status = ResultStatus.Exception;
                spResult.DisplayMessage = "There are some exception please try later";
                spResult.Message = ex.Message;
            }

            return spResult;
        }



    }
}
