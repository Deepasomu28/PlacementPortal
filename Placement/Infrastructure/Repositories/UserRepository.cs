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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InfraStructure.Repositories
{
    public class UserRepository : IUserInterface
    {
        public readonly DatabaseContext _context;
        public DynamicParameters inputParams;
        public ResultInfo spResult;
        public UserInfo userData;
        public AgencyInfo agencyData;
        public OrderCartInfo ordercartData;
        public MyOrdersInfo myordersData;
        public ProductInfo ProductData;
        public WishListInfo wishlistData;
        public PharmacyInfo pharmacyData;



        public EmailInfo emailData { get; set; }

        public UserRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<ResultInfo> AuthenticateUser(UserInfo model)
        {
            UserInfo userData = new UserInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@Password", model.Password);
                    inputParams.Add("@LoginType", model.LoginType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_AuthorizeUser", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        userData = resultData.Read<UserInfo>().FirstOrDefault();
                        spResult.Data = userData;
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
        public async Task<ResultInfo> SendOTP(UserInfo model)
        {
            UserInfo userData = new UserInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@LoginType", model.LoginType);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_SendOTP", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.emailTemplateList = resultData.Read<EmailTemplate>().ToList();
                        spResult.EmailData = resultData.Read<EmailInfo>().FirstOrDefault();

                        if (spResult.emailTemplateList.Count > 0)
                        {
                            spResult.EmailData.KeyData = spResult.emailTemplateList[0].GetTemplateData();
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

        public async Task<ResultInfo> VerifyOTP(UserInfo model)
        {
            UserInfo userData = new UserInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@OTP", model.OTP);
                    inputParams.Add("@LoginType", model.LoginType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_VerifyOTP", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> ResendOTP(UserInfo model)
        {
            UserInfo userData = new UserInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@LoginType", model.LoginType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_ResendOTP", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.emailTemplateList = resultData.Read<EmailTemplate>().ToList();
                        spResult.EmailData = resultData.Read<EmailInfo>().FirstOrDefault();

                        if (spResult.emailTemplateList.Count > 0)
                        {
                            spResult.EmailData.KeyData = spResult.emailTemplateList[0].GetTemplateData();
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
                Console.WriteLine($"Stored Procedure Error: {ex.Message}");

            }

            return spResult;
        }
        public async Task<ResultInfo> ResetPassword(UserInfo model)
        {
            UserInfo userData = new UserInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@NewPassword", model.Password);
                    inputParams.Add("@LoginType", model.LoginType);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_ResetPassword", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetUserList(FilterParamInfo model)
        {
            List<UserInfo> userList = new List<UserInfo>();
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



                    var resultData = await conn.QueryMultipleAsync("PRO_GetUserList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        userList = resultData.Read<UserInfo>().ToList();


                        foreach (var userData in userList)
                        {
                            if (!string.IsNullOrEmpty(userData.ProfilePic))
                            {
                                try
                                {
                                    userData.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(userData.ProfilePic);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        if (data.TotalCount == 0 && userList.Count >= 1)
                        {
                            data.TotalCount = userList[0].TotalCount;
                        }

                        spResult.Data = userList;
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

        public async Task<ResultInfo> UpdateUser(UserInfo model)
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
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@Name", model.Name);
                    inputParams.Add("@Phone", model.Phone);
                    inputParams.Add("@RoleId", model.RoleId);
                    inputParams.Add("@AddressLine1", model.AddressLine1);
                    inputParams.Add("@AddressLine2", model.AddressLine2);
                    inputParams.Add("@City", model.City);
                    inputParams.Add("@State", model.State);
                    inputParams.Add("@Country", model.Country);
                    inputParams.Add("@ZipCode", model.ZipCode);
                    inputParams.Add("@IsAdmin", model.IsAdmin);
                    inputParams.Add("@IsActive", model.IsActive);
                    inputParams.Add("@IsLocked", model.IsLocked);
                    inputParams.Add("@ProfilePic", model.ProfilePicData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.ProfilePicData) : "");
                    inputParams.Add("@EmployeeId", model.EmployeeId);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateUser", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteUser(UserInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                userData = new UserInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteUser", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetDashboardData(UserInfo model)
        {
            UserInfo userData = new UserInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetDashboardOverview", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var summary = resultData.Read<DashboardInfo>().FirstOrDefault();
                        var products = resultData.Read<ProductInfo>().ToList();
                        var orders = resultData.Read<OrderInfo>().ToList();
                        var monthlySales = resultData.Read<MonthlySalesInfo>().ToList();
                        var lowstock = resultData.Read<StockInfo>().ToList();


                        spResult.Data = new UserInfo
                        {
                            Summary = summary,
                            ProductDetails = products,
                            LastOrders = orders,
                            SalesByMonth = monthlySales,
                            lowstockDetails= lowstock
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

        public async Task<ResultInfo> GetAllProducts(ProductInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLProducts", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<ProductInfo>().ToList();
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
        public async Task<ResultInfo> GetAllSupplier(SupplierInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLSuppliers", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<SupplierInfo>().ToList();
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
        public async Task<ResultInfo> GetAllModules(ModuleInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLModules", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<ModuleInfo>().ToList();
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
        public async Task<ResultInfo> GetUserDetail(UserInfo model)
        {
            UserInfo data = new UserInfo();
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

                    var resultData = await conn.QueryMultipleAsync("PRO_GetUserDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        userData = resultData.Read<UserInfo, string, UserInfo>((Data, ProfilePic) =>
                        {
                            if (!string.IsNullOrEmpty(Data.ProfilePic))
                            {
                                try
                                {
                                    Data.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(Data.ProfilePic);
                                }
                                catch (Exception ex)
                                {
                                    // Handle exception (log it, etc.)
                                }
                            }

                            return Data;
                        }, splitOn: "SplitData").FirstOrDefault();
                        spResult.Data = userData;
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
        public async Task<ResultInfo> UpdatePharmacy(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyName", model.PharmacyName);
                    inputParams.Add("@OwnerName", model.OwnerName);
                    inputParams.Add("@DrugLicense", model.DrugLicenseData.UniqueFileName != "" ? JsonConvert.SerializeObject(model.DrugLicenseData) : "");
                    inputParams.Add("@ContactNumber", model.ContactNumber);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@Password", model.Password);
                    inputParams.Add("@AddressType", model.AddressType);
                    inputParams.Add("@AddressLine1", model.AddressLine1);
                    inputParams.Add("@AddressLine2", model.AddressLine2);
                    inputParams.Add("@City", model.City);
                    inputParams.Add("@State", model.State);
                    inputParams.Add("@Country", model.Country);
                    inputParams.Add("@ZipCode", model.ZipCode);
                    inputParams.Add("@GSTNumber", model.GSTNumber);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdatePharmacy", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetAgencyList(AgencyInfo model)
        {
            List<AgencyInfo> agencyList = new List<AgencyInfo>();
            spResult = new ResultInfo();

            try
            {
                AgencyInfo data = new AgencyInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetAgencyList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        agencyList = resultData.Read<AgencyInfo>().ToList();


                        foreach (var agencyData in agencyList)
                        {
                            if (!string.IsNullOrEmpty(agencyData.ProfilePic))
                            {
                                try
                                {
                                    agencyData.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.ProfilePic);
                                }
                                catch (Exception ex)
                                {

                                }
                            }

                            if (!string.IsNullOrEmpty(agencyData.Logo))
                            {
                                try
                                {
                                    agencyData.LogoData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.Logo);
                                }
                                catch (Exception ex)
                                {

                                }
                            }

                            if (!string.IsNullOrEmpty(agencyData.LicenseImage))
                            {
                                try
                                {
                                    agencyData.LicenseImageData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.LicenseImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        if (data.TotalCount == 0 && agencyList.Count >= 1)
                        {
                            data.TotalCount = agencyList[0].TotalCount;
                        }

                        spResult.Data = agencyList;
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
        public async Task<ResultInfo> GetAgencyDetail(AgencyInfo model)
            {
            spResult = new ResultInfo();
                AgencyInfo agencyData = null;
                try
                {
                    using (IDbConnection conn = _context.CreateConnection())
                    {
                        inputParams = new DynamicParameters();

                        #region Stored procedure parameter values
                        inputParams.Add("@Token", model.AuthToken);
                        inputParams.Add("@Id", model.Id);
                        inputParams.Add("@PharmacyId", model.PharmacyId);
                        #endregion

                        conn.Open();

                        var resultData = await conn.QueryMultipleAsync("PRO_GetAgencyDetail", inputParams, commandType: CommandType.StoredProcedure);
                        spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                        if (spResult.Status == ResultStatus.Success)
                        {
                        agencyData = resultData.Read<AgencyInfo>().FirstOrDefault();

                        if (agencyData != null)
                        {
                            if (!string.IsNullOrEmpty(agencyData.ProfilePic))
                            {
                                try
                                {
                                    agencyData.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.ProfilePic);
                                }
                                catch { }
                            }

                            if (!string.IsNullOrEmpty(agencyData.Products))
                            {
                                try
                                {
                                    agencyData.ProductList = JsonConvert.DeserializeObject<List<ProductInfo>>(agencyData.Products);
                                }
                                catch { }
                            }

                            if (!string.IsNullOrEmpty(agencyData.Logo))
                            {
                                try
                                {
                                    agencyData.LogoData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.Logo);
                                }
                                catch { }
                            }

                            if (!string.IsNullOrEmpty(agencyData.LicenseImage))
                            {
                                try
                                {
                                    agencyData.LicenseImageData = JsonConvert.DeserializeObject<AttachmentInfo>(agencyData.LicenseImage);
                                }
                                catch { }
                            }
                            spResult.Data = agencyData;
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
        public async Task<ResultInfo> ProductDetail(ProductInfo model)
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
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@ProductId", model.ProductId);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_ProductDetail", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> JoinAgency(AgencyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@Note", model.Note);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_JoinAgency", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> LeaveAgency(AgencyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@Reason", model.Reason);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_LeaveAgency", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetCustomerList(FilterParamInfo model)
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
                    inputParams.Add("@Filter", model.Filter);
                    inputParams.Add("@PageNo", model.PageNo);
                    inputParams.Add("@PageSize", model.PageSize);
                    inputParams.Add("@UserId", model.UserId);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetCustomerList", inputParams, commandType: CommandType.StoredProcedure);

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


        public async Task<ResultInfo> GetOrderCartList(FilterParamInfo model)
        {
            List<OrderCartInfo> ordercartList = new List<OrderCartInfo>();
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
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetOrderCartList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        ordercartList = resultData.Read<OrderCartInfo>().ToList();


                        foreach (var ordercartData in ordercartList)
                        {
                            if (!string.IsNullOrEmpty(ordercartData.ProductImage))
                            {
                                try
                                {
                                    ordercartData.ProductImageData = JsonConvert.DeserializeObject<AttachmentInfo>(ordercartData.ProductImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        if (data.TotalCount == 0 && ordercartList.Count >= 1)
                        {
                            data.TotalCount = ordercartList[0].TotalCount;
                        }

                        spResult.Data = ordercartList;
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

        public async Task<ResultInfo> UpdateOrderCart(OrderCartInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@ProductId", model.ProductId);
                    inputParams.Add("@Quantity", model.Quantity);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateOrderCart", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetMyOrdersList(FilterParamInfo model)
        {
            List<MyOrdersInfo> MyOrdersList = new List<MyOrdersInfo>();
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
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetMyOrdersList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        MyOrdersList = resultData.Read<MyOrdersInfo>().ToList();



                        if (data.TotalCount == 0 && MyOrdersList.Count >= 1)
                        {
                            data.TotalCount = MyOrdersList[0].TotalCount;
                        }

                        spResult.Data = MyOrdersList;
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


        public async Task<ResultInfo> DeleteMyOrder(MyOrdersInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                myordersData = new MyOrdersInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@OrderId", model.OrderId);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteMyOrder", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetMyOrderDetail(MyOrdersInfo model)
        {
            MyOrdersInfo data = new MyOrdersInfo();
            List<ProductInfo> ProductList = new List<ProductInfo>();

            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@OrderId", model.OrderId);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetMyOrderDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var orderDetail = resultData.Read<MyOrdersInfo>().FirstOrDefault();

                        // manually deserialize Items JSON
                        if (!string.IsNullOrEmpty(orderDetail.Items))
                        {
                            orderDetail.ItemsList = JsonConvert.DeserializeObject<List<ProductInfo>>(orderDetail.Items);
                        }

                        // decode nested product image JSON
                        if (orderDetail.ItemsList != null)
                        {
                            foreach (var item in orderDetail.ItemsList)
                            {
                                if (!string.IsNullOrEmpty(item.ProductImage))
                                {
                                    try
                                    {
                                        item.ProductImageData =
                                            JsonConvert.DeserializeObject<AttachmentInfo>(item.ProductImage);
                                    }
                                    catch { }
                                }
                            }
                        }

                        spResult.Data = orderDetail;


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
        public async Task<ResultInfo> UpdateWishList(WishListInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@ProductId", model.ProductId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateWishList", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteWishList(WishListInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                wishlistData = new WishListInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@ProductId", model.ProductId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteWishList", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetWishList(WishListInfo model)
        {
            List<WishListInfo> WishList = new List<WishListInfo>();
            spResult = new ResultInfo();
            try
            {
                WishListInfo data = new WishListInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetWishList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        WishList = resultData.Read<WishListInfo>().ToList();


                        foreach (var wishlistData in WishList)
                        {
                            if (!string.IsNullOrEmpty(wishlistData.ProductImage))
                            {
                                try
                                {
                                    wishlistData.ProductImageData = JsonConvert.DeserializeObject<AttachmentInfo>(wishlistData.ProductImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }


                        if (data.TotalCount == 0 && WishList.Count >= 1)
                        {
                            data.TotalCount = WishList[0].TotalCount;
                        }

                        spResult.Data = WishList;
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

        public async Task<ResultInfo> GetProfileDetail(PharmacyInfo model)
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
                    inputParams.Add("@LoginType", model.LoginType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetProfileDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var data = resultData.Read<PharmacyInfo>().FirstOrDefault();

                        if (data != null)
                        {
                            if (!string.IsNullOrEmpty(data.ProfilePic))
                            {
                                try
                                {
                                    data.ProfilePicData = JsonConvert.DeserializeObject<AttachmentInfo>(data.ProfilePic);
                                }
                                catch { }
                            }

                            if (!string.IsNullOrEmpty(data.DrugLicense))
                            {
                                try
                                {
                                    data.DrugLicenseData = JsonConvert.DeserializeObject<AttachmentInfo>(data.DrugLicense);
                                }
                                catch { }
                            }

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

                            if (!string.IsNullOrEmpty(data.ProfileImage))
                            {
                                try
                                {
                                    data.ProfileImageData = JsonConvert.DeserializeObject<AttachmentInfo>(data.ProfileImage);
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

        public async Task<ResultInfo> UpdateProfile(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@LoginType", model.LoginType);
                    inputParams.Add("@PharmacyName", model.PharmacyName);
                    inputParams.Add("@OwnerName", model.OwnerName);
                    inputParams.Add("@DrugLicense", model.DrugLicenseData != null ? JsonConvert.SerializeObject(model.DrugLicenseData) : null);
                    inputParams.Add("@Name", model.Name);
                    inputParams.Add("@Phone", model.Phone);
                    inputParams.Add("@Email", model.Email);
                    inputParams.Add("@ContactNumber", model.ContactNumber);
                    inputParams.Add("@Logo", model.LogoData != null ? JsonConvert.SerializeObject(model.LogoData) : null);
                    inputParams.Add("@CompanyName", model.CompanyName);
                    inputParams.Add("@GSTNumber", model.GSTNumber);
                    inputParams.Add("@ProfileImage", model.ProfileImageData != null ? JsonConvert.SerializeObject(model.ProfileImageData) : null);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateProfile", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<UserInfo>().ToList();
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

        public async Task<ResultInfo> ChangePassword(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@LoginType", model.LoginType);
                    inputParams.Add("@CurrentPassword", model.CurrentPassword);
                    inputParams.Add("@NewPassword", model.NewPassword);
                    inputParams.Add("@ConfirmPassword", model.ConfirmPassword);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_ChangePassword", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> DeleteAccount(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                pharmacyData = new PharmacyInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@LoginType", model.LoginType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteAccount", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetAgencyDashboard(AgencyDashboardInfo model)
        {
            AgencyDashboardInfo agencyData = new AgencyDashboardInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetAgencyDashboard", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var dashboardSummary = resultData.Read<AgencyDashboardInfo>().FirstOrDefault();

                        var joinedPharmacies = resultData.Read<AgencyDashboardInfo>().ToList();

                        var productStockSummary = resultData.Read<AgencyDashboardInfo>().FirstOrDefault();
                        
                        var address = resultData.Read<AgencyDashboardInfo>().ToList();

                        var dashboard = new
                        {
                            Summary = dashboardSummary,
                            Pharmacies = joinedPharmacies,
                            ProductSummary = productStockSummary,
                            AddressList = address
                        };

                        spResult.Data = dashboard;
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

        public async Task<ResultInfo> GetPharmacyList(PharmacyInfo model)
        {
            List<PharmacyInfo> pharmacyList = new List<PharmacyInfo>();
            spResult = new ResultInfo();
            try
            {
                PharmacyInfo data = new PharmacyInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@Type", model.Type);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetPharmacyList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        pharmacyList = resultData.Read<PharmacyInfo>().ToList();

                        foreach (var pharmacyData in pharmacyList)
                        {
                            if (!string.IsNullOrEmpty(pharmacyData.DrugLicense))
                            {
                                try
                                {
                                    pharmacyData.DrugLicenseData = JsonConvert.DeserializeObject<AttachmentInfo>(pharmacyData.DrugLicense);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }

                        foreach (var pharmacyData in pharmacyList)
                        {
                            if (!string.IsNullOrEmpty(pharmacyData.ProfileImage))
                            {
                                try
                                {
                                    pharmacyData.ProfileImageData = JsonConvert.DeserializeObject<AttachmentInfo>(pharmacyData.ProfileImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }

                        if (data.TotalCount == 0 && pharmacyList.Count >= 1)
                        {
                            data.TotalCount = pharmacyList[0].TotalCount;
                        }

                        spResult.Data = pharmacyList;
                        spResult.TotalCount = data.TotalCount;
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
        public async Task<ResultInfo> GetAddressList(PharmacyInfo model)
        {
            List<PharmacyInfo> pharmacyList = new List<PharmacyInfo>();
            spResult = new ResultInfo();
            try
            {
                PharmacyInfo data = new PharmacyInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetAddressList", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        pharmacyList = resultData.Read<PharmacyInfo>().ToList();
                        if (data.TotalCount == 0 && pharmacyList.Count >= 1)
                        {
                            data.TotalCount = pharmacyList[0].TotalCount;
                        }

                        spResult.Data = pharmacyList;
                        spResult.TotalCount = data.TotalCount;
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

        public async Task<ResultInfo> UpdateAddress(PharmacyInfo model)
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
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@AddressType", model.AddressType);
                    inputParams.Add("@AddressLine1", model.AddressLine1);
                    inputParams.Add("@AddressLine2", model.AddressLine2);
                    inputParams.Add("@City", model.City);
                    inputParams.Add("@State", model.State);
                    inputParams.Add("@Country", model.Country);
                    inputParams.Add("@ZipCode", model.ZipCode);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateAddress", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> DeleteAddress(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                pharmacyData = new PharmacyInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@Id", model.Id);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_DeleteAddress", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> SetDefaultAddress(PharmacyInfo model)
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
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_SetDefaultAddress", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetPharmacyOrdersList(FilterParamInfo model)
        {
            List<MyOrdersInfo> MyOrdersList = new List<MyOrdersInfo>();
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
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion


                    var resultData = await conn.QueryMultipleAsync("PRO_GetPharmacyOrdersList", inputParams, commandType: CommandType.StoredProcedure);

                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        MyOrdersList = resultData.Read<MyOrdersInfo>().ToList();


                        foreach (var myordersData in MyOrdersList)
                        {
                            if (!string.IsNullOrEmpty(myordersData.ProductImage))
                            {
                                try
                                {
                                    myordersData.ProductImageData = JsonConvert.DeserializeObject<AttachmentInfo>(myordersData.ProductImage);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }


                        if (data.TotalCount == 0 && MyOrdersList.Count >= 1)
                        {
                            data.TotalCount = MyOrdersList[0].TotalCount;
                        }

                        spResult.Data = MyOrdersList;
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

        public async Task<ResultInfo> GetPharmacyOrderDetail(MyOrdersInfo model)
        {
            MyOrdersInfo data = new MyOrdersInfo();
            List<ProductInfo> ProductList = new List<ProductInfo>();

            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@OrderId", model.OrderId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetPharmacyOrderDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        var orderDetail = resultData.Read<MyOrdersInfo>().FirstOrDefault();

                        if (!string.IsNullOrEmpty(orderDetail.Items))
                        {
                            orderDetail.ItemsList = JsonConvert.DeserializeObject<List<ProductInfo>>(orderDetail.Items);
                        }

                        if (orderDetail.ItemsList != null)
                        {
                            foreach (var item in orderDetail.ItemsList)
                            {
                                if (!string.IsNullOrEmpty(item.ProductImage))
                                {
                                    try
                                    {
                                        item.ProductImageData =
                                            JsonConvert.DeserializeObject<AttachmentInfo>(item.ProductImage);
                                    }
                                    catch { }
                                }
                            }
                        }

                        spResult.Data = orderDetail;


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

        public async Task<ResultInfo> GetProductCategoryList(ProductInfo model)
        {
            List<ProductInfo> ProductList = new List<ProductInfo>();
            spResult = new ResultInfo();

            try
            {
                ProductInfo data = new ProductInfo();
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@TherapeuticArea", model.TherapeuticArea);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion


                    var resultData = await conn.QueryMultipleAsync("PRO_GetProductCategoryList", inputParams, commandType: CommandType.StoredProcedure);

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

        public async Task<ResultInfo> UpdateProductStatus(ProductInfo model)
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
                    inputParams.Add("@Status", model.Status);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateProductStatus", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> FetchAllProducts(ProductInfo model)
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

                    var resultData = await conn.QueryMultipleAsync("PRO_FetchAllProducts", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<ProductInfo>().ToList();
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
        public async Task<ResultInfo> GetPharmacyDashboard(PharmacyDashboardInfo model)
        {
            PharmacyDashboardInfo pharmacyData = new PharmacyDashboardInfo();
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetPharmacyDashboard", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult != null && spResult.Status == ResultStatus.Success)
                    {
                        var summary = resultData.Read<PharmacyDashboardInfo>().FirstOrDefault();

                        var products = resultData.Read<ProductInfo>().ToList();
                        summary.ProductList = products;

                        var Address = resultData.Read<PharmacyInfo>().ToList();
                        summary.Address = Address;

                        spResult.Data = summary;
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
        public async Task<ResultInfo> GetcheckoutDetail(OrderCartInfo model)
        {
            OrderCartInfo data = new OrderCartInfo();
            spResult = new ResultInfo();

            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@paymentMethod", model.PaymentMethod);
                    inputParams.Add("@AdressId", model.AdressId);

                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_SaveCheckoutDetail", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        data = resultData.Read<OrderCartInfo>().FirstOrDefault();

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
        public async Task<ResultInfo> UpdateProductReview(ProductReviewInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@ProductId", model.ProductId);
                    inputParams.Add("@Rating", model.Rating);
                    inputParams.Add("@Comment", model.Comment);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateProductReview", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> GetAllPharmacy(PharmacyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();
                    #region Stored procedure paramater values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetALLPharmacy", inputParams, commandType: CommandType.StoredProcedure);
                    spResult = resultData.Read<ResultInfo>().FirstOrDefault();
                    if (spResult.Status == ResultStatus.Success)
                    {
                        spResult.Data = resultData.Read<PharmacyInfo>().ToList();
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
        public async Task<ResultInfo> UpdatePharmacyRequest(AgencyInfo model)
        {
            spResult = new ResultInfo();
            try
            {
                using (IDbConnection conn = _context.CreateConnection())
                {
                    inputParams = new DynamicParameters();

                    #region Stored procedure parameter values
                    inputParams.Add("@Token", model.AuthToken);
                    inputParams.Add("@AgencyId", model.AgencyId);
                    inputParams.Add("@PharmacyId", model.PharmacyId);
                    inputParams.Add("@Status", model.Status);
                    inputParams.Add("@Reason", model.Reason);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdatePharmacyRequest", inputParams, commandType: CommandType.StoredProcedure);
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

        public async Task<ResultInfo> GetAgencyProductList(FilterParamInfo model)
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
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion



                    var resultData = await conn.QueryMultipleAsync("PRO_GetAgencyProductList", inputParams, commandType: CommandType.StoredProcedure);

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

        public async Task<ResultInfo> GetAgencyProductDetail(ProductInfo model)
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
                    inputParams.Add("@AgencyId", model.AgencyId);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_GetAgencyProductDetail", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> UpdateOrderStatus(MyOrdersInfo model)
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
                    inputParams.Add("@OrderStatus", model.OrderStatus);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateOrderStatus", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> UpdateNotificationReadStatus(NotificationInfo model)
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
                    inputParams.Add("@UserType", model.UserType);
                    #endregion

                    conn.Open();

                    var resultData = await conn.QueryMultipleAsync("PRO_UpdateNotificationReadStatus", inputParams, commandType: CommandType.StoredProcedure);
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
        public async Task<ResultInfo> NotificationList(FilterParamInfo model)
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



                    var resultData = await conn.QueryMultipleAsync("PRO_NotificationList", inputParams, commandType: CommandType.StoredProcedure);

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



    }
}
