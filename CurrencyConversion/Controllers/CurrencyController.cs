using CurrencyConversion.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyConverter _converter;

    public CurrencyController(ICurrencyConverter converter)
    {
        _converter = converter;
    }

    [HttpGet("convert")]
    public IActionResult Convert([FromQuery] string sourceCurrency, [FromQuery] string targetCurrency, [FromQuery] decimal amount)
    {
        try
        {
            var result = _converter.Convert(sourceCurrency, targetCurrency, amount);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    [HttpPost("refresh-rates")]
    public IActionResult RefreshRates()
    {
        _converter.RefreshRates();
        return Ok(new { message = "Rates refreshed successfully" });
    }

     [HttpPost("Test")]
 public IActionResult Test()
 {
     _converter.RefreshRates();
     return Ok(new { message = "Rates refreshed successfully" });
 }

}
