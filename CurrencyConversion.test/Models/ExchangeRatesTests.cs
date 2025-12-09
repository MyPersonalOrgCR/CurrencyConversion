using CurrencyConversion.Models;
using NUnit.Framework;

namespace CurrencyConversion.test
{
    [TestFixture]
    public class ExchangeRatesTests
    {
        [Test]
        public void ExchangeRates_ShouldInitializeDictionary()
        {
            var rates = new ExchangeRates();
            Assert.IsNotNull(rates.Rates);

            rates.Rates["USD_TO_INR"] = 74M;
            Assert.AreEqual(74M, rates.Rates["USD_TO_INR"]);
        }
    }
}
