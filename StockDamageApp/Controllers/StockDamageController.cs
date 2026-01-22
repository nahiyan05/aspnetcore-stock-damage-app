using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StockDamageApp.Data;
using StockDamageApp.ViewModels;
using System.Data;
// Add this using directive at the top of the file to fix CS1069
using System.Data.Odbc;

namespace StockDamageApp.Controllers
{
    public class StockDamageController : Controller
    {
        private readonly DbOdbc _db;

        public StockDamageController(IConfiguration config)
        {
            var cs = config.GetConnectionString("DefaultConnection");
            _db = new DbOdbc(cs!);
        }

        // Page load
        public IActionResult Index()
        {
            var vm = new StockDamageVM
            {
                Date = DateTime.Now.ToString("dd/MM/yyyy"),
                VoucherNo = "AUTO-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                Godowns = LoadGodowns(),
                Items = LoadItems(),
                Currencies = LoadCurrencies(),
                Employees = LoadEmployees()
            };
            return View(vm);
        }

        // Item Name -> auto Item Code + Unit + Stock
        [HttpGet]
        public IActionResult GetItemInfo(int id)
        {
            var dt = _db.Query(@"
                SELECT s.SubItemCode, s.Unit,
                       ISNULL((SELECT TOP 1 StockQty FROM Stock WHERE SubItemCode=s.SubItemCode), 0) AS StockQty
                FROM SubItemCode s
                WHERE s.AutoSlNo = ?",
                new OdbcParameter("@p1", id)
            );

            if (dt.Rows.Count == 0) return Json(new { ok = false });

            var r = dt.Rows[0];
            return Json(new
            {
                ok = true,
                subItemCode = r["SubItemCode"].ToString(),
                unit = r["Unit"].ToString(),
                stockQty = Convert.ToDecimal(r["StockQty"])
            });
        }

        // Currency -> rate
        [HttpGet]
        public IActionResult GetCurrencyRate(int id)
        {
            var rateObj = _db.Scalar("SELECT ConversionRate FROM Currency WHERE CurrencyId = ?",
                new OdbcParameter("@p1", id)
            );

            var rate = rateObj == null ? 0 : Convert.ToDecimal(rateObj);
            return Json(new { ok = true, rate });
        }

        // Save all added rows using stored procedure SP_StockDamage_Save :contentReference[oaicite:1]{index=1}
        [HttpPost]
        public IActionResult Save([FromBody] StockDamageSaveRequest req)
        {
            if (req.Rows == null || req.Rows.Count == 0)
                return BadRequest(new { ok = false, msg = "No rows added." });

            foreach (var row in req.Rows)
            {
                // NOTE: ODBC uses positional parameters '?'
                _db.Query(@"EXEC SP_StockDamage_Save ?,?,?,?,?,?,?,?,?,?,?,?,?",
                    new OdbcParameter("@p1", req.VoucherNo),
                    new OdbcParameter("@p2", row.GodownName),
                    new OdbcParameter("@p3", row.SubItemCode),
                    new OdbcParameter("@p4", "NA"),                    // Batch default NA
                    new OdbcParameter("@p5", row.CurrencyName),
                    new OdbcParameter("@p6", row.Quantity),
                    new OdbcParameter("@p7", row.Rate),
                    new OdbcParameter("@p8", row.AmountBDT),
                    new OdbcParameter("@p9", row.ExchangeRate),
                    new OdbcParameter("@p10", row.TotalAmount),
                    new OdbcParameter("@p11", "Stock Damage"),         // Dr A/C Head default
                    new OdbcParameter("@p12", req.EmployeeName),
                    new OdbcParameter("@p13", req.Comments ?? "")
                );
            }

            return Json(new { ok = true, msg = "Saved successfully!" });
        }

        // ---------- Dropdown loaders ----------
        private List<SelectListItem> LoadGodowns()
        {
            var dt = _db.Query("SELECT GodownName FROM Godown ORDER BY AutoSlNo");
            return dt.AsEnumerable().Select(x => new SelectListItem
            {
                Value = x["GodownName"].ToString(),
                Text = x["GodownName"].ToString()
            }).ToList();
        }

        private List<SelectListItem> LoadItems()
        {
            var dt = _db.Query("SELECT AutoSlNo, SubItemName FROM SubItemCode ORDER BY AutoSlNo");
            return dt.AsEnumerable().Select(x => new SelectListItem
            {
                Value = x["AutoSlNo"].ToString(), // id for AJAX
                Text = x["SubItemName"].ToString()
            }).ToList();
        }

        private List<SelectListItem> LoadCurrencies()
        {
            var dt = _db.Query("SELECT CurrencyId, CurrencyName FROM Currency ORDER BY CurrencyId");
            return dt.AsEnumerable().Select(x => new SelectListItem
            {
                Value = x["CurrencyId"].ToString(),
                Text = x["CurrencyName"].ToString()
            }).ToList();
        }

        private List<SelectListItem> LoadEmployees()
        {
            var dt = _db.Query("SELECT EmployeeName FROM Employee ORDER BY EmployeeId");
            return dt.AsEnumerable().Select(x => new SelectListItem
            {
                Value = x["EmployeeName"].ToString(),
                Text = x["EmployeeName"].ToString()
            }).ToList();
        }
    }
}
