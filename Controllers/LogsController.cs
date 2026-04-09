using Microsoft.AspNetCore.Mvc;

namespace SoretechTest.Controllers
{
    [Route("api/logs")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly IBlockService _blockService;

        public LogsController(IBlockService blockService)
        {
            _blockService = blockService;
        }

        [HttpGet("blocked-attempts")]
        public IActionResult GetBlockedAttempts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var logs = _blockService.GetLogs(page, pageSize);

            var failedAttempts = new
            {
                TotalCount = logs.Items.Count(l => l.IsBlocked),
                Items = logs.Items.Where(l => l.IsBlocked)
            };

            return Ok(failedAttempts);
        }
    }
}