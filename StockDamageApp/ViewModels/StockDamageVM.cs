using Microsoft.AspNetCore.Mvc.Rendering;

namespace StockDamageApp.ViewModels
{
    public class StockDamageVM
    {
        public string Date { get; set; } = "";
        public string VoucherNo { get; set; } = "";
        public string DrACHead { get; set; } = "Stock Damage";

        public List<SelectListItem> Godowns { get; set; } = new();
        public List<SelectListItem> Items { get; set; } = new();
        public List<SelectListItem> Currencies { get; set; } = new();
        public List<SelectListItem> Employees { get; set; } = new();
    }
}
