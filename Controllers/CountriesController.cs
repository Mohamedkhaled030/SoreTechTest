using Microsoft.AspNetCore.Mvc;

namespace IpBlockerApi.Controllers
{
    /// <summary>
    /// API Controller responsible for managing blocked countries.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly IBlockService _blockService;

        public CountriesController(IBlockService blockService)
        {
            _blockService = blockService;
        }

        /// <summary>
        /// Adds a country to the permanent block list.
        /// </summary>
        [HttpPost("block")]
        public IActionResult BlockCountry([FromBody] string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return BadRequest("Country code is required.");

            var added = _blockService.BlockCountry(countryCode);
            if (!added) return Conflict("Country is already blocked.");

            return Ok(new { Message = $"{countryCode} has been blocked." });
        }

        /// <summary>
        /// Removes a country from the block list.
        /// </summary>
        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            var removed = _blockService.UnblockCountry(countryCode);
            if (!removed) return NotFound("Country not found in block list.");

            return Ok(new { Message = $"{countryCode} has been unblocked." });
        }

        /// <summary>
        /// Temporarily blocks a country for a specified duration.
        /// </summary>
        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] TemporalBlockRequest request)
        {
            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                return BadRequest("Duration must be between 1 and 1440 minutes.");

            var added = _blockService.AddTemporalBlock(request.CountryCode, request.DurationMinutes);
            if (!added) return Conflict("Country is already blocked.");

            return Ok(new { Message = $"{request.CountryCode} blocked for {request.DurationMinutes} minutes." });
        }

        /// <summary>
        /// Retrieves a paginated and searchable list of blocked countries.
        /// </summary>
        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string search = null)
        {
            var result = _blockService.GetBlockedCountries(page, pageSize, search);
            return Ok(result);
        }
    }

    /// <summary>
    /// Data Transfer Object (DTO) for temporal block requests.
    /// </summary>
    public class TemporalBlockRequest
    {
        public string CountryCode { get; set; }
        public int DurationMinutes { get; set; }
    }
}