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
    public class OrderRepository : IOrderInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public OrderInfo orderData;

        public OrderRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<ResultInfo> GetOrderList(FilterParamInfo model)
        {
            List<OrderInfo> OrderList = new List<OrderInfo>();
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



                    var resultData = await conn.QueryMultipleAsync("PRO_GetOrderList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        OrderList = resultData.Read<OrderInfo>().ToList();

                        
                        if (data.TotalCount == 0 && OrderList.Count >= 1)
                        {
                            data.TotalCount = OrderList[0].TotalCount;
                        }

                        spResult.Data = OrderList;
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

        public async Task<ResultInfo> UpdateOrder(OrderInfo model)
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
                    inputParams.Add("@CustomerName", model.CustomerName);
                    inputParams.Add("@OrderDate", model.OrderDate);
                    inputParams.Add("@PrescriptionStatus", model.PrescriptionStatus);
                    inputParams.Add("@PhoneNumber", model.PhoneNumber);
                    inputParams.Add("@AddressLine1", model.AddressLine1);
                    inputParams.Add("@AddressLine2", model.AddressLine2);
                    inputParams.Add("@City", model.City);
                    inputParams.Add("@State", model.State);
                    inputParams.Add("@Country", model.Country);
                    inputParams.Add("@ZipCode", model.ZipCode);
                    inputParams.Add("@TotalAmount", model.TotalAmount);
                    inputParams.Add("@PaymentStatus", model.PaymentStatus);
                    inputParams.Add("@PaymentMethod", model.PaymentMethod);
                    inputParams.Add("@DeliveryType", model.DeliveryType);
                    inputParams.Add("@DeliveryStatus", model.DeliveryStatus);
                    inputParams.Add("@DeliveryPerson", model.DeliveryPerson);
                    inputParams.Add("@DeliveryDate",
       model.DeliveryDate == DateTime.MinValue
           ? ""
           : model.DeliveryDate.ToString("yyyy-MM-dd"));
                    inputParams.Add("@DeliveryProof",
    (model.DeliveryProofData != null &&
     !string.IsNullOrWhiteSpace(model.DeliveryProofData.UniqueFileName))
        ? JsonConvert.SerializeObject(model.DeliveryProofData)
        : "");
                    var itemsJson = (model.Items != null && model.Items.Any())
                        ? JsonConvert.SerializeObject(model.Items)
                        : null;

                    inputParams.Add("@Items", itemsJson, DbType.String);
                    inputParams.Add("@Prescription", model.PrescriptionData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.PrescriptionData) : "");
                    inputParams.Add("@Notes", model.Notes);
                    inputParams.Add("@IsConfirm", model.IsConfirm);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateOrders", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteOrder(OrderInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                orderData = new OrderInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteOrders", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetOrderDetail(OrderInfo model)
        {
            OrderInfo data = new OrderInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetOrdersDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        orderData = resultData.Read<OrderInfo, string, OrderInfo>((Data, SplitData) =>
                        {
                            if (!string.IsNullOrEmpty(Data.Prescription))
                            {
                                try
                                {
                                    Data.PrescriptionData = JsonConvert.DeserializeObject<AttachmentInfo>(Data.Prescription);
                                }
                                catch (Exception ex)
                                {
                                    // Handle exception (log it, etc.)
                                }
                            }

                            if (!string.IsNullOrEmpty(Data.DeliveryProof))
                            {
                                try
                                {
                                    Data.DeliveryProofData = JsonConvert.DeserializeObject<AttachmentInfo>(Data.DeliveryProof);
                                }
                                catch (Exception ex)
                                {
                                    // Handle exception (log it, etc.)
                                }
                            }

                            if (!string.IsNullOrEmpty(Data.ItemsJson)) 
                            {
                                try
                                {
                                    Data.Items = JsonConvert.DeserializeObject<List<OrderItem>>(Data.ItemsJson);
                                }
                                catch (Exception ex)
                                {
                                    // Handle exception (log it, etc.)
                                }
                            }

                            return Data;
                        }, splitOn: "SplitData").FirstOrDefault();
                        spResult.Data = orderData;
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
