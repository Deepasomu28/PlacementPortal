using Core.Entities;
using Core.Interfaces;
using Core.Models;
using Dapper;
using InfraStructure.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.Repositories
{
    public class RoleRepository : IRoleInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public EmailInfo emailData { get; set; }
        public RoleInfo RoleData;

        public RoleRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<ResultInfo> GetAllRoles(RoleInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLRoles", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<RoleInfo>().ToList();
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
        public async Task<ResultInfo> GetList(FilterParamInfo model)
        {
            List<RoleInfo> RoleList = new List<RoleInfo>();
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
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetRoleList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        RoleList = resultData.Read<RoleInfo>().ToList();
                        if (data.TotalCount == 0 && RoleList.Count >= 1)
                        {
                            data.TotalCount = RoleList[0].TotalCount;
                        }

                        spResult.Data = RoleList;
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

        public async Task<ResultInfo> Update(RoleInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@Name", model.Name);
                    inputParams.Add("@Permissions", JsonConvert.SerializeObject(model.Permissions));
                    inputParams.Add("@ModuleId", model.ModuleId);
                    inputParams.Add("@Status", model.Status);
                    inputParams.Add("@Description", model.Description);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateRole", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> Delete(RoleInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                RoleData = new RoleInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteRole", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetDetail(RoleInfo model)
        {
            RoleInfo data = new RoleInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetRoleDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        data = resultData.Read<RoleInfo, string, RoleInfo>((role, permissionsJson) =>
                        {
                            if (!string.IsNullOrEmpty(permissionsJson))
                            {
                                try
                                {
                                    role.Permissions = JsonConvert.DeserializeObject<List<PermissionModule>>(permissionsJson);
                                }
                                catch (Exception ex)
                                {
                                    // log or handle bad JSON
                                }
                            }

                            return role;
                        }, splitOn: "Permissions").FirstOrDefault();
                        spResult.Data = data;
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
