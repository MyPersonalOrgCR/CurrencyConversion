using CurrencyConversion.Models;
using NUnit.Framework;

namespace CurrencyConversion.test
{
    [TestFixture]
    public class ConversionResultTests
    {
        [Test]
        public void ConversionResult_ShouldSetPropertiesCorrectly()
        {
            var result = new ConversionResult
            {
                ExchangeRate = 1.5M,
                ConvertedAmount = 150M
            };

            Assert.AreEqual(1.5M, result.ExchangeRate);
            Assert.AreEqual(150M, result.ConvertedAmount);
        }
    }
}
