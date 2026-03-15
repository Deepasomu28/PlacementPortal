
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
    public class ReportRepository : IReportInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
 
        public ReportRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GenerateReport(ReportInfo model)
        {
            ReportInfo reportData = new ReportInfo();
            List<StockInfo> inventoryReport = new List<StockInfo>();
            List<ProductInfo> productsReport = new List<ProductInfo>(); 
            List<OrderInfo> ordersReport = new List<OrderInfo>();
            List<StockInfo> productExpiryReport = new List<StockInfo>();
            List<ProductInfo> mostSellingProductsReport = new List<ProductInfo>();
            List<ProductInfo> lowSellingProductsReport = new List<ProductInfo>();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@ReportType", model.ReportType);
                    inputParams.Add("@DateRangeType", model.DateRangeType);
                    inputParams.Add("@FromDate", model.FromDate);
                    inputParams.Add("@ToDate", model.ToDate);
                    inputParams.Add("@UserId", model.UserId);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_ReportPreviewData", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();

                    if (spResult.Status == ResultStatus.Success)
                    {
                        var summary = resultData.Read<ReportInfo>().FirstOrDefault();

                        if (model.ReportType == "InventoryReport")
                        {
                            inventoryReport = resultData.Read<StockInfo>().ToList();
                        }
                        else if (model.ReportType == "ProductsReport")
                        {
                            productsReport = resultData.Read<ProductInfo>().ToList();
                        }
                        else if (model.ReportType == "OrdersReport")
                        {
                            ordersReport = resultData.Read<OrderInfo>().ToList();
                        }
                        else if (model.ReportType == "ProductExpiryReport")
                        {
                            productExpiryReport = resultData.Read<StockInfo>().ToList();
                        }
                        else if (model.ReportType == "MostSellingProductsReport")
                        {
                            mostSellingProductsReport = resultData.Read<ProductInfo>().ToList();
                        }
                        else if (model.ReportType == "LowSellingProductsReport")
                        {
                            lowSellingProductsReport = resultData.Read<ProductInfo>().ToList();
                        }

                        spResult.Data = new ReportInfo
                        {
                            Summary = summary,
                            InventoryReport = inventoryReport,
                            ProductsReport = productsReport,
                            OrdersReport = ordersReport,
                            ProductExpiryReport = productExpiryReport,
                            MostSellingProductsReport = mostSellingProductsReport,
                            LowSellingProductsReport = lowSellingProductsReport
                        };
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
