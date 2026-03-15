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
    public class StockRepository : IStockInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public StockInfo StockData;

        public StockRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GetStockList(FilterParamInfo model)
        {
            List<StockInfo> StockList = new List<StockInfo>();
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



                    var resultData = await conn.QueryMultipleAsync("PRO_GetStockList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        StockList = resultData.Read<StockInfo>().ToList();
                        if (data.TotalCount == 0 && StockList.Count >= 1)
                        {
                            data.TotalCount = StockList[0].TotalCount;
                        }

                        spResult.Data = StockList;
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

        public async Task<ResultInfo> UpdateStock(StockInfo model)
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
                    inputParams.Add("@ProductId", model.ProductId);
                    inputParams.Add("@SupplierId", model.SupplierId);
                    inputParams.Add("@BatchNumber", model.BatchNumber);
                    inputParams.Add("@UOM", model.UOM);
                    inputParams.Add("@Quantity", model.Quantity);
                    inputParams.Add("@ItemQuantity", model.ItemQuantity);
                    inputParams.Add("@WayofSale", model.WayofSale);
                    inputParams.Add("@Location", model.Location);
                    inputParams.Add("@MFD", model.MFD);
                    inputParams.Add("@ExpiredDate", model.ExpiredDate);
                    inputParams.Add("@Description", model.Description);
                    inputParams.Add("@PurchaseRate", model.PurchaseRate);
                    inputParams.Add("@RetailPrice", model.RetailPrice);
                    inputParams.Add("@MRP", model.MRP);
                    inputParams.Add("@IsReadyToSale", model.IsReadyToSale);
                    inputParams.Add("@TotalQuantity", model.TotalQuantity);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateStock", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteStock(StockInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                StockData = new StockInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteStock", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetStockDetail(StockInfo model)
        {
            StockInfo data = new StockInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetStockDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        data = resultData.Read<StockInfo>().FirstOrDefault();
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
        public async Task<ResultInfo> GetAllStocks(StockInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLStocks", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<StockInfo>().ToList();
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
