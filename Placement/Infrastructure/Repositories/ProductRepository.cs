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
    public class ProductRepository : IProductInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public ProductInfo ProductData;

        public ProductRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GetProductList(FilterParamInfo model)
        {
            List<ProductInfo> ProductList = new List<ProductInfo>();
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



                    var resultData = await conn.QueryMultipleAsync("PRO_GetProductList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        ProductList = resultData.Read<ProductInfo>().ToList();


                        foreach (var ProductData in ProductList)
                        {
                            if (!string.IsNullOrEmpty(ProductData.ProductImage))
                            {
                                try
                                {
                                    ProductData.ProductImageData = JsonConvert.DeserializeObject<AttachmentInfo>(ProductData.ProductImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }


                        if (data.TotalCount == 0 && ProductList.Count >= 1)
                        {
                            data.TotalCount = ProductList[0].TotalCount;
                        }

                        spResult.Data = ProductList;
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

        public async Task<ResultInfo> UpdateProduct(ProductInfo model)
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
                    inputParams.Add("@BrandName", model.BrandName);
                    inputParams.Add("@CombinationName", model.CombinationName);
                    inputParams.Add("@TherapeuticArea", model.TherapeuticArea);
                    inputParams.Add("@SKU", model.SKU);
                    inputParams.Add("@DosageForm", model.DosageForm);
                    inputParams.Add("@Strength", model.Strength);
                    inputParams.Add("@Status", model.Status);
                    inputParams.Add("@LowStockAlertThreshold", model.LowStockAlertThreshold);
                    inputParams.Add("@Description", model.Description);
                    inputParams.Add("@ProductImage", model.ProductImageData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.ProductImageData) : "");
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateProduct", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteProduct(ProductInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                ProductData = new ProductInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteProduct", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetProductDetail(ProductInfo model)
        {
            ProductInfo data = new ProductInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetProductDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                        {
                            ProductData = resultData.Read<ProductInfo, string, ProductInfo>((Data, Image) =>
                            {
                                if (!string.IsNullOrEmpty(Data.ProductImage))
                                {
                                    try
                                    {
                                        Data.ProductImageData = JsonConvert.DeserializeObject<AttachmentInfo>(Data.ProductImage);
                                    }
                                    catch (Exception ex)
                                    {
                                        // Handle exception (log it, etc.)
                                    }
                                }

                                return Data;
                            }, splitOn: "SplitData").FirstOrDefault();
                            spResult.Data = ProductData;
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
