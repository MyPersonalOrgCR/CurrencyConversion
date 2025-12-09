namespace CurrencyConversion.Models
{
    public class ExchangeRates
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }

}
