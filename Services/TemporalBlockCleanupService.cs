namespace IpBlockerApi.Services
{
    /// <summary>
    /// A hosted background service that runs continuously for the lifetime of the application.
    /// Responsible for periodically sweeping the in-memory storage to clean up expired temporal blocks.
    /// </summary>
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly IBlockService _blockService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TemporalBlockCleanupService"/> class.
        /// </summary>
        /// <param name="blockService">The singleton instance of the block service used to manage countries.</param>
        public TemporalBlockCleanupService(IBlockService blockService)
        {
            _blockService = blockService;
        }

        /// <summary>
        /// Executes the background operation.
        /// </summary>
        /// <param name="stoppingToken">A cancellation token triggered when the application is shutting down to ensure a graceful exit.</param>
        /// <returns>A task that represents the long-running background operation.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Continue running the loop until the application requests a shutdown.
            while (!stoppingToken.IsCancellationRequested)
            {
                _blockService.RemoveExpiredBlocks();

                // Pause the background task for 5 minutes before the next sweep.
                // Passing the stoppingToken ensures the delay can be interrupted immediately if the app shuts down.
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}