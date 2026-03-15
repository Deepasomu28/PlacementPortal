using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace naariBazaar.Constants
{
    public static class ApiInfo
    {
        public const string USER_BASE = "user";
        public const string USER_AUTHENTICATE = USER_BASE + "/authenticate";
        public const string USER_SENDOTP = USER_BASE + "/sendotp";
        public const string USER_VERIFYOTP = USER_BASE + "/verifyotp";
        public const string USER_RESENDOTP = USER_BASE + "/resendotp";
        public const string USER_RESETPASSWORD = USER_BASE + "/resetpassword";
        public const string USER_DASHBOARD = USER_BASE + "/getdashboarddata";
        public const string GET_ALLPRODUCT = USER_BASE + "/getallproducts";
        public const string GET_ALLSUPPLIER = USER_BASE + "/getallsupplier";
        public const string GET_ALLMODULES = USER_BASE + "/getallmodules";
        public const string GET_CUSTOMER_LIST = USER_BASE + "/getcustomer";
        public const string FETCH_ALLPRODUCT = USER_BASE + "/fetchallproducts";
        public const string GET_PHARMACYLIST = USER_BASE + "/getallpharmacy";

        public const string USER_ROLE_BASE = "role";
        public const string GET_ROLE_LIST = USER_ROLE_BASE + "/list";
        public const string ROLE_UPDATE = USER_ROLE_BASE + "/update";
        public const string ROLE_DELETE = USER_ROLE_BASE + "/delete";
        public const string GET_ROLE_DETAIL = USER_ROLE_BASE + "/detail";
        public const string GET_ALLROLES = USER_ROLE_BASE + "/getallroles";

        public const string USER_PRODUCT_BASE = "product";
        public const string GET_PRODUCT_LIST = USER_PRODUCT_BASE + "/list";
        public const string PRODUCT_UPDATE = USER_PRODUCT_BASE + "/update";
        public const string PRODUCT_DELETE = USER_PRODUCT_BASE + "/delete";
        public const string GET_PRODUCT_DETAIL = USER_PRODUCT_BASE + "/detail";

        public const string USER_SUPPLIER_BASE = "supplier";
        public const string GET_SUPPLIER_LIST = USER_SUPPLIER_BASE + "/list";
        public const string SUPPLIER_UPDATE = USER_SUPPLIER_BASE + "/update";
        public const string SUPPLIER_DELETE = USER_SUPPLIER_BASE + "/delete";
        public const string GET_SUPPLIER_DETAIL = USER_SUPPLIER_BASE + "/detail";

        public const string USER_USER_BASE = "user";
        public const string GET_USER_LIST = USER_USER_BASE + "/list";
        public const string USER_UPDATE = USER_USER_BASE + "/update";
        public const string USER_DELETE = USER_USER_BASE + "/delete";
        public const string GET_USER_DETAIL = USER_USER_BASE + "/detail";
        public const string FILE_UPLOAD = "file/upload";
        public const string FILE_DELETE = "file/delete";

        public const string USER_STOCK_BASE = "stock";
        public const string GET_STOCK_LIST = USER_STOCK_BASE + "/list";
        public const string STOCK_UPDATE = USER_STOCK_BASE + "/update";
        public const string STOCK_DELETE = USER_STOCK_BASE + "/delete";
        public const string GET_STOCK_DETAIL = USER_STOCK_BASE + "/detail";
        public const string GET_ALLSTOCKS = USER_STOCK_BASE + "/getallstocks";

        public const string USER_ORDER_BASE = "order";
        public const string GET_ORDER_LIST = USER_ORDER_BASE + "/list";
        public const string ORDER_UPDATE = USER_ORDER_BASE + "/update";
        public const string ORDER_DELETE = USER_ORDER_BASE + "/delete";
        public const string GET_ORDER_DETAIL = USER_ORDER_BASE + "/detail";

        public const string REPORT_BASE = "report";
        public const string GET_REPORT_DETAIL = REPORT_BASE + "/generatereport";
        
        public const string USER_SETTING_BASE = "setting";
        public const string SETTING_UPDATE = USER_SETTING_BASE + "/update";
        public const string GET_SETTING_DETAIL = USER_SETTING_BASE + "/detail";
        public const string GET_SETTING_DETAILBYID = USER_SETTING_BASE + "/getsettingsdetail";


        public const string USER_NOTIFICATION_BASE = "notification";
        public const string NOTIFICATION_UPDATE = USER_NOTIFICATION_BASE + "/update";
        public const string GET_NOTIFICATION_LIST = USER_NOTIFICATION_BASE + "/list";
        public const string GET_NOTIFY_LIST = USER_NOTIFICATION_BASE + "/notifylist";
        public const string NOTIFICATION_READSTATUS = USER_BASE + "/updatenotificationreadstatus";

        public const string USER_DISCOUNT_BASE = "discount";
        public const string GET_DISCOUNT_LIST = USER_DISCOUNT_BASE + "/list";
        public const string DISCOUNT_UPDATE = USER_DISCOUNT_BASE + "/update";
        public const string DISCOUNT_DELETE = USER_DISCOUNT_BASE + "/delete";
        public const string GET_DISCOUNT_DETAIL = USER_DISCOUNT_BASE + "/detail";
        public const string GET_PRODUCTSLIST = USER_DISCOUNT_BASE + "/getproductslist";

    }
}



