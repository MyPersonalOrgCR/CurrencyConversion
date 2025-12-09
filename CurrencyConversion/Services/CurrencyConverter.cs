using CurrencyConversion.Models;
using System.Text.Json;

namespace CurrencyConversion.Services
{
    public class CurrencyConverter : ICurrencyConverter
    {
        private readonly ILogger<CurrencyConverter> _logger;
        private readonly string _filePath = "exchangeRates.json";
        private Dictionary<string, decimal> _rates;

        public CurrencyConverter(ILogger<CurrencyConverter> logger)
        {
            _logger = logger;
            LoadRates();
        }

        private void LoadRates()
        {
            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException("Exchange rates file not found");
            }

            var json = File.ReadAllText(_filePath);
            _rates = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)!;

            // Override from environment variables
            foreach (var key in _rates.Keys.ToList())
            {
                var envValue = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrEmpty(envValue) && decimal.TryParse(envValue, out var value))
                {
                    _rates[key] = value;
                }
            }

            _logger.LogInformation("Exchange rates loaded successfully");
        }

        public void RefreshRates() => LoadRates();

        public decimal GetExchangeRate(string sourceCurrency, string targetCurrency)
        {
            var key = $"{sourceCurrency.ToUpper()}_TO_{targetCurrency.ToUpper()}";
            if (!_rates.ContainsKey(key))
            {
                throw new ArgumentException($"Currency conversion from {sourceCurrency} to {targetCurrency} is not supported.");
            }
            return _rates[key];
        }

        public ConversionResult Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            if (amount < 0) throw new ArgumentException("Amount must be greater than or equal to zero");

            var rate = GetExchangeRate(sourceCurrency, targetCurrency);
            var convertedAmount = amount * rate;
            _logger.LogInformation("Converted {Amount} {Source} to {ConvertedAmount} {Target} using rate {Rate}",
                amount, sourceCurrency, convertedAmount, targetCurrency, rate);

            return new ConversionResult
            {
                ExchangeRate = rate,
                ConvertedAmount = convertedAmount
            };
        }
    }

}
