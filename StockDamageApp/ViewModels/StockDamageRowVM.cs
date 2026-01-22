namespace StockDamageApp.ViewModels
{
    public class StockDamageRowVM
    {
        public string GodownName { get; set; } = "";
        public string SubItemName { get; set; } = "";
        public string SubItemCode { get; set; } = "";
        public string BatchNo { get; set; } = "NA";
        public string CurrencyName { get; set; } = "";

        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal AmountBDT { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
