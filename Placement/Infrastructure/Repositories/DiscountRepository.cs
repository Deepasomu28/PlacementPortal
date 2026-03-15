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
    public class DiscountRepository : IDiscountInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public DiscountInfo discountData;

        public DiscountRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GetDiscountList(FilterParamInfo model)
        {
            List<DiscountInfo> discountList = new List<DiscountInfo>();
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
                    inputParams.Add("@Filter", model.type);
                    inputParams.Add("@PageNo", model.PageNo);
                    inputParams.Add("@PageSize", model.PageSize);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetDiscountList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        discountList = resultData.Read<DiscountInfo>().ToList();
                        if (data.TotalCount == 0 && discountList.Count >= 1)
                        {
                            data.TotalCount = discountList[0].TotalCount;
                        }

                        spResult.Data = discountList;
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

        public async Task<ResultInfo> UpdateDiscount(DiscountInfo model)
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
                    inputParams.Add("@DiscountName", model.DiscountName);
                    inputParams.Add("@DiscountCode", model.DiscountCode);
                    inputParams.Add("@DiscountType", model.DiscountType);
                    inputParams.Add("@StartDate", model.StartDate);
                    inputParams.Add("@EndDate", model.EndDate);
                    inputParams.Add("@DiscountAmount", model.DiscountAmount);
                    inputParams.Add("@DiscountFor", model.DiscountFor);
                    inputParams.Add("@DosageForm", model.DosageForm);
                    inputParams.Add("@Category", model.Category);
                    inputParams.Add("@Pharmacy", JsonConvert.SerializeObject(model.Pharmacy));
                    inputParams.Add("@IsActive", model.IsActive);
                    inputParams.Add("@Type", model.Type);
                    inputParams.Add("@ProductList", JsonConvert.SerializeObject(model.Products));
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateDiscount", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteDiscount(DiscountInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                discountData = new DiscountInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteDiscount", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetDiscountDetail(DiscountInfo model)
        {
            DiscountInfo data = new DiscountInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetDiscountDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        data = resultData.Read<DiscountInfo>().FirstOrDefault();
                        data.Products = resultData.Read<DiscountForProductsInfo>().ToList();
                        data.Pharmacy = resultData.Read<DiscountForPharmacyInfo>().ToList();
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
        public async Task<ResultInfo> GetProductsList(DiscountForProductsInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken); 
                    inputParams.Add("@DosageForm", model.DosageForm);
                    inputParams.Add("@UserId", model.UserId);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetProductsList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<DiscountForProductsInfo>().ToList();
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
