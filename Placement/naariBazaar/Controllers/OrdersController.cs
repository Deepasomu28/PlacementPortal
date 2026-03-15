
using Core.Entities;
using Core.Models;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Constants;
using naariBazaar.Helper;
using naariBazaar.Models;
using Rotativa.AspNetCore;
using naariBazaar.Filters;

namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("")]
    [HasPermission("orders")]
    public class OrdersController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }

        public OrdersController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
            GlobalData globalInfo, IOptions<JwtSetting> jwtConfig, IOptions<LogInfo> logSetting,
            ICompositeViewEngine viewEngineConfig)
            : base(configuration, httpClient, viewEngineConfig, logSetting, jwtConfig, sessionManager)
        {
            _configuration = configuration;
            globalValue = globalInfo;
            _jwtConfig = jwtConfig.Value;
            sessionData = sessionManager;
        }

        [HttpGet]
        [Route("/orders/list")]
        public async Task<IActionResult> Index()
        {
            FilterParamInfo data = new FilterParamInfo();
            ResultInfo result = await GetList("", "", "", "", "", 1, 10,"{}");

            if (result.Status == ResultStatus.Success)
            {
                data.ItemList = JsonConvert.DeserializeObject<List<OrderInfo>>(result.Data.ToString());
                data.PageNo = 1;
                data.TotalCount = result.TotalCount;
                data.PageSize = 10;
            }

            return View(data);
        }

        public async Task<ResultInfo> GetList(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            var inputData = new
            {
                Token = string.IsNullOrEmpty(token) ? "" : token,
                SearchKey = string.IsNullOrEmpty(searchKey) ? "" : searchKey,
                SortBy = string.IsNullOrEmpty(sortBy) ? "" : sortBy,
                SortOrder = string.IsNullOrEmpty(sortOrder) ? "" : sortOrder,
                Filter = string.IsNullOrEmpty(filter) ? "" : filter,
                PageNo = pageNo ?? 1,
                PageSize = pageSize ?? 10,
                type = type,
                UserId = sessionData.LoggedUserId
            };

            ResultInfo result = await CallAPI(ApiInfo.GET_ORDER_LIST, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return result;
        }

        [HttpGet]
        [Route("/orders/filterlist")]
        public async Task<IActionResult> GetListPage(string token, string searchKey, string sortBy, string sortOrder, string filter, int? pageNo, int? pageSize, string type)
        {
            FilterParamInfo pageModel = new FilterParamInfo();
            ResultInfo result = await GetList(token, searchKey, sortBy, sortOrder, filter, pageNo, pageSize,type);

            if (result.Status == ResultStatus.Success)
            {
                pageModel.ItemList = JsonConvert.DeserializeObject<List<OrderInfo>>(result.Data.ToString());
            }
            var partialViewResult = PartialView("~/Views/Orders/_List.cshtml", pageModel.ItemList);
            result.Data = await ConvertViewToString(this.ControllerContext, partialViewResult, "OrdersController_GetListPage");
            return Json(result);
        }

        [HttpPost]
        [Route("/orders/update")]
        public async Task<IActionResult> UpdateDetail([FromBody] OrderInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.ORDER_UPDATE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpPost]
        [Route("orders/delete")]
        public async Task<IActionResult> Delete([FromBody] OrderInfo model)
        {
            model.UserId = sessionData.LoggedUserId;
            ResultInfo result = await CallAPI(ApiInfo.ORDER_DELETE, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            return Json(result);
        }

        [HttpGet]
        [Route("/orders/detail")]
        public async Task<IActionResult> Detail(Int64 id)
        {
            OrderInfo data = new OrderInfo();
            ResultInfo result = new ResultInfo();

            if (id > 0)
            {
                var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
                result = await CallAPI(ApiInfo.GET_ORDER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

                if (result.Status == ResultStatus.Success)
                {
                    data = JsonConvert.DeserializeObject<OrderInfo>(result.Data.ToString());

                }
            }
            else
            {
                data.Id = 0;
            }
            var inputData = new RoleInfo
            {
                UserId = sessionData.LoggedUserId
            };
            var prodResult = await CallAPI(ApiInfo.GET_ALLSTOCKS, inputData, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            if (prodResult.Status == ResultStatus.Success && prodResult.Data != inputData)
            {
                data.ProductList = JsonConvert.DeserializeObject<List<StockInfo>>(prodResult.Data.ToString());
            }

          var jsonFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/data/countries.json");
            var countryList = JsonConvert.DeserializeObject<List<CountryInfo>>(System.IO.File.ReadAllText(jsonFile));

            // Country dropdown
            var countries = countryList
                            .OrderBy(c => c.name)
                            .Select(c => new SelectListItem { Value = c.name, Text = c.name })
                            .ToList();
            ViewBag.Countries = countries;

            // Dictionary for dynamic state lookup
            var countryStates = countryList.ToDictionary(c => c.name, c => c.states);
            ViewBag.CountryStates = countryStates;
            return View(data);
        }
        [HttpGet]
        [Route("/orders/view")]
        public async Task<IActionResult> View(Int64 id)
        {
            OrderInfo data = new OrderInfo();

            ResultInfo result = new ResultInfo();
            if (id > 0)
            {
                data.Id = id;
                var inputRequest = new
                {
                    Id = id,
                    UserId = sessionData.LoggedUserId

                };

                #region Getting Event Detail
                result = await CallAPI(ApiInfo.GET_ORDER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);
                #endregion
                try
                {
                    if (result.Status == ResultStatus.Success)
                    {
                        data = JsonConvert.DeserializeObject<OrderInfo>(result.Data.ToString());
                        if (data == null)
                            return NotFound("Order not found");

                        // Fetch all products
                        var prodResult = await CallAPI(ApiInfo.GET_ALLPRODUCT, new { UserId = sessionData.LoggedUserId }, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
                        List<ProductInfo> productList = new List<ProductInfo>();
                        if (prodResult.Status == ResultStatus.Success && prodResult.Data != null)
                            productList = JsonConvert.DeserializeObject<List<ProductInfo>>(prodResult.Data.ToString());

                        // Map ProductId to ProductName
                        if (data.Items != null)
                        {
                            foreach (var item in data.Items)
                            {
                                var prod = productList.FirstOrDefault(p => p.ProductId == item.ProductId);
                                if (prod != null)
                                    item.ProductName = prod.ProductName;
                                else
                                {
                                    item.ProductName = "N/A";
                                    Console.WriteLine($"No product found for ProductId={item.ProductId}");
                                }
                            }

                        }
                    }

                }
                catch (Exception ex)
                {
                    result.Status = ResultStatus.Exception;
                }
            }
            else
            {
                data.Id = 0;
            }
            return View(data);
        }

        [HttpGet]
        [Route("/orders/receipt")]
        public async Task<IActionResult> Receipt(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid order id");

            var inputRequest = new { Id = id, UserId = sessionData.LoggedUserId };
            ResultInfo result = await CallAPI(ApiInfo.GET_ORDER_DETAIL, inputRequest, EncryptionInfo.GetAuthToken(), HttpMethod.Get);

            if (result.Status != ResultStatus.Success || result.Data == null)
                return NotFound("Order not found");

            var order = JsonConvert.DeserializeObject<OrderInfo>(result.Data.ToString());

            if (order == null)
                return NotFound("Order not found");

            // Fetch all products
            var prodResult = await CallAPI(ApiInfo.GET_ALLPRODUCT, new { UserId = sessionData.LoggedUserId }, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
            List<ProductInfo> productList = new List<ProductInfo>();
            if (prodResult.Status == ResultStatus.Success && prodResult.Data != null)
                productList = JsonConvert.DeserializeObject<List<ProductInfo>>(prodResult.Data.ToString());

            // Map ProductId to ProductName
            if (order.Items != null)
            {
                foreach (var item in order.Items)
                {
                    var prod = productList.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (prod != null)
                        item.ProductName = prod.ProductName;
                    else
                    {
                        item.ProductName = "N/A";
                        Console.WriteLine($"No product found for ProductId={item.ProductId}");
                    }
                }

            }

            return new ViewAsPdf("Receipt", order)
            {
                FileName = $"OrderReceipt_{id}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait
            };
        }


    }
} 