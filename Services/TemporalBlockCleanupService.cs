namespace IpBlockerApi.Services
{
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly IBlockService _blockService;

        public TemporalBlockCleanupService(IBlockService blockService)
        {
            _blockService = blockService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _blockService.RemoveExpiredBlocks();
                // الروبوت ينام لمدة 5 دقائق
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}