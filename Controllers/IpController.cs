using Microsoft.AspNetCore.Mvc;
using SoretechTest.IpBlockerApi.Models;
using SoretechTest.Services.Abstruct;

namespace SoretechTest.Controllers
{
    /// <summary>
    /// API Controller responsible for IP geolocation lookups and access verification.
    /// </summary>
    [Route("api/ip")]
    [ApiController]
    public class IpController : ControllerBase
    {
        private readonly IBlockService _blockService;
        private readonly IIpLookupService _ipLookupService;

        public IpController(IBlockService blockService, IIpLookupService ipLookupService)
        {
            _blockService = blockService;
            _ipLookupService = ipLookupService;
        }

        private string GetCallerIp()
        {
            var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',').First().Trim();
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            // Fallback to a real IP for local development testing (localhost returns ::1 or 127.0.0.1)
            if (ip == "127.0.0.1" || ip == "::1" || string.IsNullOrEmpty(ip))
            {
                return "156.205.100.5";
            }

            return ip;
        }

        /// <summary>
        /// Looks up the country details for a specific IP. Uses the caller's IP if none is provided.
        /// </summary>
        [HttpGet("lookup")]
        public async Task<IActionResult> LookupIp([FromQuery] string? ipAddress)
        {
            var ipToLookup = string.IsNullOrWhiteSpace(ipAddress) ? GetCallerIp() : ipAddress;
            var countryCode = await _ipLookupService.GetCountryCodeAsync(ipToLookup);

            if (string.IsNullOrEmpty(countryCode))
                return BadRequest(new { Message = "Could not determine the country for this IP." });

            return Ok(new { IpAddress = ipToLookup, CountryCode = countryCode });
        }

        /// <summary>
        /// Verifies if the caller's IP originates from a blocked country and logs the attempt.
        /// </summary>
        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var callerIp = GetCallerIp();
            var countryCode = await _ipLookupService.GetCountryCodeAsync(callerIp);

            if (string.IsNullOrEmpty(countryCode))
                return BadRequest(new { Message = "Could not determine your country." });

            var isBlocked = _blockService.IsCountryBlocked(countryCode);

            var log = new BlockAttemptLog
            {
                IpAddress = callerIp,
                Timestamp = DateTime.UtcNow,
                CountryCode = countryCode,
                IsBlocked = isBlocked,
                UserAgent = Request.Headers["User-Agent"].ToString()
            };

            _blockService.LogAttempt(log);

            if (isBlocked)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "Access Denied. Your country is blocked.", CountryCode = countryCode });
            }

            return Ok(new { Message = "Access Granted. Your country is not blocked.", CountryCode = countryCode });
        }
    }
}