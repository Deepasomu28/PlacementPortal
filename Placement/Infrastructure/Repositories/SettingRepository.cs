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
    public class SettingRepository : ISettingInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public SettingInfo settingData;

        public SettingRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> UpdateSetting(SettingInfo model)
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
                    inputParams.Add("@CompanyName", model.CompanyName);
                    inputParams.Add("@ContactPersonName", model.ContactPersonName);
                    inputParams.Add("@ContactEmail", model.ContactEmail);
                    inputParams.Add("@ContactNo", model.ContactNo);
                    inputParams.Add("@SupportEmail", model.SupportEmail);
                    inputParams.Add("@SupportContactNo", model.SupportContactNo);
                    inputParams.Add("@Logo", model.LogoData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.LogoData) : "");
                    inputParams.Add("@AddressLine1", model.AddressLine1);
                    inputParams.Add("@AddressLine2", model.AddressLine2);
                    inputParams.Add("@City", model.City);
                    inputParams.Add("@State", model.State);
                    inputParams.Add("@Country", model.Country);
                    inputParams.Add("@ZipCode", model.ZipCode);
                    inputParams.Add("@Rating", model.Rating);
                    inputParams.Add("@IsJoined", model.IsJoined);
                    inputParams.Add("@LicenseNumber", model.LicenseNumber);
                    inputParams.Add("@LicenseImage", model.LicenseImageData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.LicenseImageData) : "");
                    inputParams.Add("@GSTNumber", model.GSTNumber);
                    inputParams.Add("@CurrencyType", model.CurrencyType);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateSettings", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetSettingDetail(SettingInfo model)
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
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetSettingsDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var data = resultData.Read<SettingInfo>().FirstOrDefault();

                        if (data != null)
                        {
                            if (!string.IsNullOrEmpty(data.Logo))
                            {
                                try
                                {
                                    data.LogoData = JsonConvert.DeserializeObject<AttachmentInfo>(data.Logo);
                                }
                                catch { }
                            }

                            if (!string.IsNullOrEmpty(data.LicenseImage))
                            {
                                try
                                {
                                    data.LicenseImageData = JsonConvert.DeserializeObject<AttachmentInfo>(data.LicenseImage);
                                }
                                catch { }
                            }

                            spResult.Data = data;
                        }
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

        public async Task<ResultInfo> GetSettingDetailById(SettingInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetSettingsDetailById", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<SettingInfo>().FirstOrDefault();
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
