namespace StockDamageApp.ViewModels
{
    public class StockDamageSaveRequest
    {
        public string VoucherNo { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string Comments { get; set; } = "";
        public List<StockDamageRowVM> Rows { get; set; } = new();
    }
}
