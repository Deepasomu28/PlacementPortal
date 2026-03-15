using Core.Entities;
using Core.Interfaces;
using InfraStructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserInterface
    {
        private readonly UserRepository _repo;

        public UserService(UserRepository repo)
        {
            _repo = repo;
        }
        public async Task<ResultInfo> AuthenticateUser(UserInfo model)
        {
            return await _repo.AuthenticateUser(model);
        }
        public async Task<ResultInfo> SendOTP(UserInfo model)
        {
            return await _repo.SendOTP(model);
        }
        public async Task<ResultInfo> VerifyOTP(UserInfo model)
        {
            return await _repo.VerifyOTP(model);
        }
        public async Task<ResultInfo> ResendOTP(UserInfo model)
        {
            return await _repo.ResendOTP(model);
        }
        public async Task<ResultInfo> ResetPassword(UserInfo model)
        {
            return await _repo.ResetPassword(model);
        }
        public async Task<ResultInfo> GetDashboardData(UserInfo model)
        {
            return await _repo.GetDashboardData(model);
        }
        public async Task<ResultInfo> GetAllProducts(ProductInfo model)
        {
            return await _repo.GetAllProducts(model);
        }
        public async Task<ResultInfo> GetAllSupplier(SupplierInfo model)
        {
            return await _repo.GetAllSupplier(model);
        }
        public async Task<ResultInfo> GetAllModules(ModuleInfo model)
        {
            return await _repo.GetAllModules(model);
        }
        public async Task<ResultInfo> GetUserList(FilterParamInfo model)
        {
            return await _repo.GetUserList(model);
        }
        public async Task<ResultInfo> UpdateUser(UserInfo model)
        {
            return await _repo.UpdateUser(model);
        }
        public async Task<ResultInfo> DeleteUser(UserInfo model)
        {
            return await _repo.DeleteUser(model);
        }
        public async Task<ResultInfo> GetUserDetail(UserInfo model)
        {
            return await _repo.GetUserDetail(model);
        }
        public async Task<ResultInfo> UpdatePharmacy(PharmacyInfo model)
        {
            return await _repo.UpdatePharmacy(model);
        }
        public async Task<ResultInfo> GetAgencyList(AgencyInfo model)
        {
            return await _repo.GetAgencyList(model);
        }
        public async Task<ResultInfo> GetAgencyDetail(AgencyInfo model)
        {
            return await _repo.GetAgencyDetail(model);
        }
        public async Task<ResultInfo> ProductDetail(ProductInfo model)
        {
            return await _repo.ProductDetail(model);
        }
        public async Task<ResultInfo> JoinAgency(AgencyInfo model)
        {
            return await _repo.JoinAgency(model);
        }
        public async Task<ResultInfo> LeaveAgency(AgencyInfo model)
        {
            return await _repo.LeaveAgency(model);
        }
        public async Task<ResultInfo> GetOrderCartList(FilterParamInfo model)
        {
            return await _repo.GetOrderCartList(model);
        }
        public async Task<ResultInfo> UpdateOrderCart(OrderCartInfo model)
        {
            return await _repo.UpdateOrderCart(model);
        }
        public async Task<ResultInfo> GetMyOrdersList(FilterParamInfo model)
        {
            return await _repo.GetMyOrdersList(model);
        }
        public async Task<ResultInfo> DeleteMyOrder(MyOrdersInfo model)
        {
            return await _repo.DeleteMyOrder(model);
        }
        public async Task<ResultInfo> GetMyOrderDetail(MyOrdersInfo model)
        {
            return await _repo.GetMyOrderDetail(model);
        }
        public async Task<ResultInfo> GetCustomerList(FilterParamInfo model)
        {
            return await _repo.GetCustomerList(model);
        }
        public async Task<ResultInfo> UpdateWishList(WishListInfo model)
        {
            return await _repo.UpdateWishList(model);
        }
        public async Task<ResultInfo> DeleteWishList(WishListInfo model)
        {
            return await _repo.DeleteWishList(model);
        }
        public async Task<ResultInfo> GetWishList(WishListInfo model)
        {
            return await _repo.GetWishList(model);
        }
        public async Task<ResultInfo> GetProfileDetail(PharmacyInfo model)
        {
            return await _repo.GetProfileDetail(model);
        }
        public async Task<ResultInfo> UpdateProfile(PharmacyInfo model)
        {
            return await _repo.UpdateProfile(model);
        }
        public async Task<ResultInfo> ChangePassword(PharmacyInfo model)
        {
            return await _repo.ChangePassword(model);
        }
        public async Task<ResultInfo> DeleteAccount(PharmacyInfo model)
        {
            return await _repo.DeleteAccount(model);
        }
        public async Task<ResultInfo> GetAgencyDashboard(AgencyDashboardInfo model)
        {
            return await _repo.GetAgencyDashboard(model);
        }
        public async Task<ResultInfo> GetPharmacyList(PharmacyInfo model)
        {
            return await _repo.GetPharmacyList(model);
        }
        public async Task<ResultInfo> SetDefaultAddress(PharmacyInfo model)
        {
            return await _repo.SetDefaultAddress(model);
        }
        public async Task<ResultInfo> GetAddressList(PharmacyInfo model)
        {
            return await _repo.GetAddressList(model);
        }
        public async Task<ResultInfo> DeleteAddress(PharmacyInfo model)
        {
            return await _repo.DeleteAddress(model);
        }
        public async Task<ResultInfo> UpdateAddress(PharmacyInfo model)
        {
            return await _repo.UpdateAddress(model);
        }
        public async Task<ResultInfo> GetPharmacyOrdersList(FilterParamInfo model)
        {
            return await _repo.GetPharmacyOrdersList(model);
        }
        public async Task<ResultInfo> GetPharmacyOrderDetail(MyOrdersInfo model)
        {
            return await _repo.GetPharmacyOrderDetail(model);
        }
        public async Task<ResultInfo> GetProductCategoryList(ProductInfo model)
        {
            return await _repo.GetProductCategoryList(model);
        }
        public async Task<ResultInfo> UpdateProductStatus(ProductInfo model)
        {
            return await _repo.UpdateProductStatus(model);
        }
        public async Task<ResultInfo> FetchAllProducts(ProductInfo model)
        {
            return await _repo.FetchAllProducts(model);
        }
        public async Task<ResultInfo> GetPharmacyDashboard(PharmacyDashboardInfo model)
        {
            return await _repo.GetPharmacyDashboard(model);
        }
        public async Task<ResultInfo> GetcheckoutDetail(OrderCartInfo model)
        {
            return await _repo.GetcheckoutDetail(model);
        }
        public async Task<ResultInfo> UpdateProductReview(ProductReviewInfo model)
        {
            return await _repo.UpdateProductReview(model);
        }
        public async Task<ResultInfo> GetAllPharmacy(PharmacyInfo model)
        {
            return await _repo.GetAllPharmacy(model);
        }
        public async Task<ResultInfo> UpdatePharmacyRequest(AgencyInfo model)
        {
            return await _repo.UpdatePharmacyRequest(model);
        }
        public async Task<ResultInfo> GetAgencyProductList(FilterParamInfo model)
        {
            return await _repo.GetAgencyProductList(model);
        }
        public async Task<ResultInfo> GetAgencyProductDetail(ProductInfo model)
        {
            return await _repo.GetAgencyProductDetail(model);
        }
        public async Task<ResultInfo> UpdateOrderStatus(MyOrdersInfo model)
        {
            return await _repo.UpdateOrderStatus(model);
        }
        public async Task<ResultInfo> UpdateNotificationReadStatus(NotificationInfo model)
        {
            return await _repo.UpdateNotificationReadStatus(model);
        }
        public async Task<ResultInfo> NotificationList(FilterParamInfo model)
        {
            return await _repo.NotificationList(model);
        }
    }
}
