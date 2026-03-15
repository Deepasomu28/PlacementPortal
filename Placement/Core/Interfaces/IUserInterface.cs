using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IUserInterface
    {
        Task<ResultInfo> AuthenticateUser(UserInfo model);
        Task<ResultInfo> SendOTP(UserInfo model);
        Task<ResultInfo> VerifyOTP(UserInfo model);
        Task<ResultInfo> ResendOTP(UserInfo model);
        Task<ResultInfo> ResetPassword(UserInfo model);
        Task<ResultInfo> GetDashboardData(UserInfo model);
        Task<ResultInfo> GetAllProducts(ProductInfo model);
        Task<ResultInfo> GetAllSupplier(SupplierInfo model);
        Task<ResultInfo> GetAllModules(ModuleInfo model);
        Task<ResultInfo> GetUserList(FilterParamInfo model);
        Task<ResultInfo> GetCustomerList(FilterParamInfo model);
        Task<ResultInfo> UpdateUser(UserInfo model);
        Task<ResultInfo> DeleteUser(UserInfo model);
        Task<ResultInfo> GetUserDetail(UserInfo model);
        Task<ResultInfo> UpdatePharmacy(PharmacyInfo model);
        Task<ResultInfo> GetAgencyList(AgencyInfo model);
        Task<ResultInfo> GetAgencyDetail(AgencyInfo model);
        Task<ResultInfo> ProductDetail(ProductInfo model);
        Task<ResultInfo> JoinAgency(AgencyInfo model);
        Task<ResultInfo> LeaveAgency(AgencyInfo model);
        Task<ResultInfo> GetOrderCartList(FilterParamInfo model);
        Task<ResultInfo> UpdateOrderCart(OrderCartInfo model);
        Task<ResultInfo> GetMyOrdersList(FilterParamInfo model);
        Task<ResultInfo> DeleteMyOrder(MyOrdersInfo model);
        Task<ResultInfo> GetMyOrderDetail(MyOrdersInfo model);
        Task<ResultInfo> UpdateWishList (WishListInfo model);
        Task<ResultInfo> DeleteWishList(WishListInfo model);
        Task<ResultInfo> GetWishList(WishListInfo model);
        Task<ResultInfo> GetProfileDetail(PharmacyInfo model);
        Task<ResultInfo> UpdateProfile(PharmacyInfo model);
        Task<ResultInfo> ChangePassword(PharmacyInfo model);
        Task<ResultInfo> DeleteAccount(PharmacyInfo model);
        Task<ResultInfo> GetAgencyDashboard(AgencyDashboardInfo model);
        Task<ResultInfo> GetPharmacyList(PharmacyInfo model);
        Task<ResultInfo> SetDefaultAddress(PharmacyInfo model);
        Task<ResultInfo> GetAddressList(PharmacyInfo model);
        Task<ResultInfo> DeleteAddress(PharmacyInfo model);
        Task<ResultInfo> UpdateAddress(PharmacyInfo model);
        Task<ResultInfo> GetPharmacyOrdersList(FilterParamInfo model);
        Task<ResultInfo> GetAllPharmacy(PharmacyInfo model);
        //Task<ResultInfo> GetPharmacyOrdersList(MyOrdersInfo model);
        Task<ResultInfo> GetPharmacyOrderDetail(MyOrdersInfo model);
        Task<ResultInfo> GetProductCategoryList(ProductInfo model);
        Task<ResultInfo> UpdateProductStatus(ProductInfo model);
        Task<ResultInfo> FetchAllProducts(ProductInfo model);
        Task<ResultInfo> GetPharmacyDashboard(PharmacyDashboardInfo model);
        Task<ResultInfo> UpdateProductReview(ProductReviewInfo model);
        Task<ResultInfo> GetcheckoutDetail(OrderCartInfo model);
        Task<ResultInfo> UpdatePharmacyRequest(AgencyInfo model);
        Task<ResultInfo> GetAgencyProductList(FilterParamInfo model);
        Task<ResultInfo> GetAgencyProductDetail(ProductInfo model);
        Task<ResultInfo> UpdateOrderStatus(MyOrdersInfo model);
        Task<ResultInfo> UpdateNotificationReadStatus(NotificationInfo model);
        Task<ResultInfo> NotificationList(FilterParamInfo model);



    }
}
