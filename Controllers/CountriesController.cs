
using Microsoft.AspNetCore.Mvc;
using SoretechTest.Services.Abstruct;
using SoretechTest.Services.IpBlockerApi.Services;

namespace IpBlockerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly IBlockService _blockService;

        public CountriesController(IBlockService blockService)
        {
            _blockService = blockService;
        }

        [HttpPost("block")]
        public IActionResult BlockCountry([FromBody] string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return BadRequest("Country code is required.");

            var added = _blockService.BlockCountry(countryCode);
            if (!added) return Conflict("Country is already blocked.");

            return Ok(new { Message = $"{countryCode} has been blocked." });
        }

        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            var removed = _blockService.UnblockCountry(countryCode);
            if (!removed) return NotFound("Country not found in block list.");

            return Ok(new { Message = $"{countryCode} has been unblocked." });
        }

        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] TemporalBlockRequest request)
        {
            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                return BadRequest("Duration must be between 1 and 1440 minutes.");

            var added = _blockService.AddTemporalBlock(request.CountryCode, request.DurationMinutes);
            if (!added) return Conflict("Country is already blocked.");

            return Ok(new { Message = $"{request.CountryCode} blocked for {request.DurationMinutes} minutes." });
        }

        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string search = null)
        {
            var result = _blockService.GetBlockedCountries(page, pageSize, search);
            return Ok(result);
        }
    }

    public class TemporalBlockRequest
    {
        public string CountryCode { get; set; }
        public int DurationMinutes { get; set; }
    }
}