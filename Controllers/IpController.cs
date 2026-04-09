using Microsoft.AspNetCore.Mvc;
using SoretechTest.IpBlockerApi.Models;
using SoretechTest.Services.Abstruct;

namespace SoretechTest.Controllers
{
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


            if (ip == "127.0.0.1" || ip == "::1" || string.IsNullOrEmpty(ip))
            {
                return "156.205.100.5";
            }

            return ip;
        }


        [HttpGet("lookup")]
        public async Task<IActionResult> LookupIp([FromQuery] string? ipAddress)
        {
            // إذا لم يرسل المستخدم IP في الرابط، نلتقط الـ IP الخاص به تلقائياً
            var ipToLookup = string.IsNullOrWhiteSpace(ipAddress) ? GetCallerIp() : ipAddress;

            var countryCode = await _ipLookupService.GetCountryCodeAsync(ipToLookup);

            if (string.IsNullOrEmpty(countryCode))
                return BadRequest(new { Message = "Could not determine the country for this IP." });

            return Ok(new { IpAddress = ipToLookup, CountryCode = countryCode });
        }

        // 5. Verify If IP is Blocked
        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            // 1. التقاط الـ IP الخاص بالمتصل
            var callerIp = GetCallerIp();

            // 2. سؤال الخدمة الخارجية عن كود الدولة
            var countryCode = await _ipLookupService.GetCountryCodeAsync(callerIp);

            if (string.IsNullOrEmpty(countryCode))
                return BadRequest(new { Message = "Could not determine your country." });

            // 3. التحقق مما إذا كانت الدولة في قائمة الحظر
            var isBlocked = _blockService.IsCountryBlocked(countryCode);

            // 4. تسجيل المحاولة (Logging)
            var log = new BlockAttemptLog
            {
                IpAddress = callerIp,
                Timestamp = DateTime.UtcNow,
                CountryCode = countryCode,
                IsBlocked = isBlocked,
                UserAgent = Request.Headers["User-Agent"].ToString() // التقاط اسم المتصفح أو التطبيق
            };

            _blockService.LogAttempt(log);

            // الرد النهائي بناءً على حالة الحظر
            if (isBlocked)
            {
                // إرجاع 403 Forbidden لأن المستخدم ممنوع من الدخول
                return StatusCode(StatusCodes.Status403Forbidden, new { Message = "Access Denied. Your country is blocked.", CountryCode = countryCode });
            }

            return Ok(new { Message = "Access Granted. Your country is not blocked.", CountryCode = countryCode });
        }
    }
}