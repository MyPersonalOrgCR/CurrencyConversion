using CurrencyConversion.Services;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace CurrencyConversion.test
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
            [TestCase("USD", "EUR", 10, 8.5)]
            public void Convert_ValidCurrencies_ShouldReturnCorrectAmount(string source, string target, decimal amount, decimal expected)
            {
                var result = _converter.Convert(source, target, amount);
                Assert.AreEqual(Math.Round(expected, 1), Math.Round(result.ConvertedAmount, 1));
                Assert.Greater(result.ExchangeRate, 0);
            }

            [Test]
            public void Convert_InvalidCurrency_ShouldThrowArgumentException()
            {
                var ex = Assert.Throws<ArgumentException>(() => _converter.Convert("USD", "ABC", 1));
                Assert.That(ex.Message, Is.EqualTo("Currency conversion from USD to ABC is not supported."));
            }

            [Test]
            public void Convert_NegativeAmount_ShouldThrowArgumentException()
            {
                var ex = Assert.Throws<ArgumentException>(() => _converter.Convert("USD", "INR", -5));
                Assert.That(ex.Message, Is.EqualTo("Amount must be greater than or equal to zero"));
            }

            [Test]
            public void RefreshRates_ShouldReloadRatesWithoutException()
            {
                Assert.DoesNotThrow(() => _converter.RefreshRates());
            }

            [Test]
            public void GetExchangeRate_ShouldReturnCorrectRate()
            {
                var rate = _converter.GetExchangeRate("USD", "INR");
                Assert.AreEqual(74, rate);
            }
        }
    }


