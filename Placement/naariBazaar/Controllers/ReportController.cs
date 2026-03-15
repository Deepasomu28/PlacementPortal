
using ClosedXML.Excel;
using Core.Entities;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using naariBazaar.Constants;
using naariBazaar.Helper;
using naariBazaar.Models;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json.Linq;
using NuGet.ContentModel;
using naariBazaar.Filters;
using System.Drawing;
using System.Net;
using System.Security.Policy;
using System.Text;
namespace naariBazaar.Controllers
{
    [IgnoreAntiforgeryToken]
    [Route("report")]
    [HasPermission("reports")]
    public class ReportController : BaseController
    {
        private readonly IConfiguration _configuration;
        private JwtSetting _jwtConfig;
        public SessionManager sessionData { get; set; }
        public GlobalData globalValue { get; set; }

        public ReportController(IConfiguration configuration, IHttpClientFactory httpClient, SessionManager sessionManager,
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
        [Route("")]
        public async Task<IActionResult> Index()
        {
            ReportInfo data = new ReportInfo();

            return View(data);
        }

        [HttpPost]
        [Route("reportpreview")]
        public async Task<IActionResult> Report([FromBody] ReportInfo model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(400, "Request body is null or invalid. (ReportInfo model is null)");
                }
                // 🔸 Call API and get report data
                model.UserId = sessionData.LoggedUserId;
                ResultInfo result = await CallAPI(ApiInfo.GET_REPORT_DETAIL, model, EncryptionInfo.GetAuthToken(), HttpMethod.Post);
                if (result == null)
                {
                    return StatusCode(500, "API call returned null ResultInfo.");
                }

                if (result.Data == null)
                {
                    return StatusCode(500, "API call returned null Data.");
                }

                ReportInfo? reportData = null;

                try
                {
                    reportData = JsonConvert.DeserializeObject<ReportInfo>(result.Data.ToString());
                }
                catch (Exception exJson)
                {
                    return StatusCode(500, $"Failed to deserialize API response to ReportInfo. Raw Data: {result.Data}, Error: {exJson.Message}");
                }

                if (reportData == null)
                {
                    return StatusCode(500, "Deserialized report data is null.");
                }


                // 🔸 View Action (just show in page)
                if (model.ActionType == "View")
                {
                    TempData["ReportData"] = JsonConvert.SerializeObject(reportData);
                    return Json(new { redirectUrl = Url.Action("ReportList") });
                }

                // 🔸 Download Action
                else if (model.ActionType == "Download")
                {
                    bool noData =
                           (reportData.OrdersReport == null || !reportData.OrdersReport.Any()) &&
                           (reportData.ProductsReport == null || !reportData.ProductsReport.Any()) &&
                           (reportData.InventoryReport == null || !reportData.InventoryReport.Any()) &&
                           (reportData.LowSellingProductsReport == null || !reportData.LowSellingProductsReport.Any()) &&
                           (reportData.MostSellingProductsReport == null || !reportData.MostSellingProductsReport.Any()) &&
                           (reportData.ProductExpiryReport == null || !reportData.ProductExpiryReport.Any());

                    if (noData)
                    {
                        Response.Clear();
                        Response.StatusCode = 200;
                        Response.Headers["Content-Encoding"] = "identity"; // 👈 prevent compression issues
                        Response.ContentType = "application/json";

                        string json = "{\"success\": false, \"message\": \"No data available for download\"}";
                        return Content(json, "application/json");
                    }

                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Report");

                        switch (reportData.Summary?.ReportType)
                        {
                            case "OrdersReport":
                                ws.Cell(1, 1).Value = "Order ID";
                                ws.Cell(1, 2).Value = "Customer Name";
                                ws.Cell(1, 3).Value = "Date";
                                ws.Cell(1, 4).Value = "Total Amount";
                                ws.Cell(1, 5).Value = "Payment Status";

                                int orderRow = 2;
                                foreach (var o in reportData.OrdersReport)
                                {
                                    ws.Cell(orderRow, 1).Value = o.Id;
                                    ws.Cell(orderRow, 2).Value = o.CustomerName;
                                    ws.Cell(orderRow, 3).Value = o.OrderDate.ToString("dd/MM/yyyy");
                                    ws.Cell(orderRow, 4).Value = o.TotalAmount;
                                    ws.Cell(orderRow, 5).Value = o.PaymentStatus;
                                    orderRow++;
                                }
                                break;

                            case "ProductsReport":
                                ws.Cell(1, 1).Value = "Product Name";
                                ws.Cell(1, 2).Value = "SKU";
                                ws.Cell(1, 3).Value = "Therapeutic Area";
                                ws.Cell(1, 4).Value = "Status";

                                int prodRow = 2;
                                foreach (var p in reportData.ProductsReport)
                                {
                                    ws.Cell(prodRow, 1).Value = p.ProductName;
                                    ws.Cell(prodRow, 2).Value = p.SKU;
                                    ws.Cell(prodRow, 3).Value = p.TherapeuticArea;
                                    ws.Cell(prodRow, 4).Value = p.Status;
                                    prodRow++;
                                }
                                break;

                            case "InventoryReport":
                                ws.Cell(1, 1).Value = "Product Name";
                                ws.Cell(1, 2).Value = "Category";
                                ws.Cell(1, 3).Value = "Stock";
                                ws.Cell(1, 4).Value = "Status";
                                ws.Cell(1, 5).Value = "Last Updated";

                                int invRow = 2;
                                foreach (var i in reportData.InventoryReport)
                                {
                                    ws.Cell(invRow, 1).Value = i.ProductName;
                                    ws.Cell(invRow, 2).Value = i.Category;
                                    ws.Cell(invRow, 3).Value = i.Quantity;
                                    ws.Cell(invRow, 4).Value = i.Status;
                                    ws.Cell(invRow, 5).Value = i.LastUpdated;
                                    invRow++;
                                }
                                break;

                            case "LowSellingProductsReport":
                                ws.Cell(1, 1).Value = "Product Name";
                                ws.Cell(1, 2).Value = "Category";
                                ws.Cell(1, 3).Value = "Units Sold";
                                ws.Cell(1, 4).Value = "Revenue";
                                ws.Cell(1, 5).Value = "Trend";

                                int lowselRow = 2;
                                foreach (var i in reportData.LowSellingProductsReport)
                                {
                                    ws.Cell(lowselRow, 1).Value = i.ProductName;
                                    ws.Cell(lowselRow, 2).Value = i.Category;
                                    ws.Cell(lowselRow, 3).Value = i.UnitsSold;
                                    ws.Cell(lowselRow, 4).Value = i.Revenue;
                                    ws.Cell(lowselRow, 5).Value = "Down";
                                    lowselRow++;
                                }
                                break;

                            case "MostSellingProductsReport":
                                ws.Cell(1, 1).Value = "Product Name";
                                ws.Cell(1, 2).Value = "Category";
                                ws.Cell(1, 3).Value = "Units Sold";
                                ws.Cell(1, 4).Value = "Revenue";
                                ws.Cell(1, 5).Value = "Trend";

                                int mostselRow = 2;
                                foreach (var i in reportData.MostSellingProductsReport)
                                {
                                    ws.Cell(mostselRow, 1).Value = i.ProductName;
                                    ws.Cell(mostselRow, 2).Value = i.Category;
                                    ws.Cell(mostselRow, 3).Value = i.UnitsSold;
                                    ws.Cell(mostselRow, 4).Value = i.Revenue;
                                    ws.Cell(mostselRow, 5).Value = "Up";
                                    mostselRow++;
                                }
                                break;

                            case "ProductExpiryReport":
                                ws.Cell(1, 1).Value = "Product Name";
                                ws.Cell(1, 2).Value = "Category";
                                ws.Cell(1, 3).Value = "Batch";
                                ws.Cell(1, 4).Value = "Unit Of Measurement";
                                ws.Cell(1, 5).Value = "Quantity";
                                ws.Cell(1, 6).Value = "Way Of Sale";
                                ws.Cell(1, 7).Value = "Location";
                                ws.Cell(1, 8).Value = "Expiry Date";
                                ws.Cell(1, 9).Value = "Status";

                                int proexpRow = 2;
                                foreach (var i in reportData.ProductExpiryReport)
                                {
                                    ws.Cell(proexpRow, 1).Value = i.ProductName;
                                    ws.Cell(proexpRow, 2).Value = i.Category;
                                    ws.Cell(proexpRow, 3).Value = i.BatchNumber;
                                    ws.Cell(proexpRow, 4).Value = i.UOM;
                                    ws.Cell(proexpRow, 5).Value = i.CurrentStock;
                                    ws.Cell(proexpRow, 6).Value = i.WayofSale;
                                    ws.Cell(proexpRow, 7).Value = i.Location;
                                    ws.Cell(proexpRow, 8).Value = i.ExpiredDate;
                                    ws.Cell(proexpRow, 9).Value = i.Status;
                                    proexpRow++;
                                }
                                break;

                            default:
                                return StatusCode(400, $"Unknown or missing ReportType: {reportData.Summary?.ReportType}");
                        }

                        ws.Columns().AdjustToContents();

                        using (var stream = new MemoryStream())
                        {
                            workbook.SaveAs(stream);
                            stream.Position = 0;
                            string fileName = $"{reportData.Summary?.ReportType ?? "Report"}_{DateTime.Now:yyyy-MM-dd}.xlsx";
                            Response.Headers["Content-Disposition"] = $"attachment; filename=\"{fileName}\"";
                            return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                fileName);
                        }
                    }
                }

                return BadRequest("Invalid ActionType. Must be 'View' or 'Download'.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Report action failed: {ex.Message} {ex.StackTrace}");
            }
        }

        [HttpGet("view")]
        public IActionResult ReportList()
        {
            if (TempData["ReportData"] == null)
                return RedirectToAction("Index");

            var reportData = JsonConvert.DeserializeObject<ReportInfo>(TempData["ReportData"].ToString());
            return View(reportData);
        }
    }
}
