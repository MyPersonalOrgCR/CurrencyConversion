using CurrencyConversion.Models;

namespace CurrencyConversion.Services
{
    public interface ICurrencyConverter
    {
        decimal GetExchangeRate(string sourceCurrency, string targetCurrency);
        ConversionResult Convert(string sourceCurrency, string targetCurrency, decimal amount);
        void RefreshRates();
    }

}
