using CurrencyConversion.Services;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CurrencyConverterAPI.Tests
{
    [TestFixture]
    public class CurrencyConverterTests
    {
        private ICurrencyConverter _converter;

        [SetUp]
        public void Setup()
        {
            var mockLogger = new Mock<ILogger<CurrencyConverter>>();
            _converter = new CurrencyConverter(mockLogger.Object);
        }

        [Test]
        [TestCase("USD", "INR", 1, 74)]
        [TestCase("INR", "USD", 100, 1.3)]
        public void Convert_ValidCurrencies_ShouldReturnCorrectAmount(string source, string target, decimal amount, decimal expected)
        {
            var result = _converter.Convert(source, target, amount);
            Assert.AreEqual(expected, Math.Round(result.ConvertedAmount, 1));
        }

        [Test]
        public void Convert_InvalidCurrency_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _converter.Convert("USD", "ABC", 1));
        }

        [Test]
        public void Convert_NegativeAmount_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => _converter.Convert("USD", "INR", -5));
        }
    }
}
