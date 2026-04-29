using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyService.Functions
{
    public class ScheduledFunction
    {
        private readonly ILogger<ScheduledFunction> _logger;

        public ScheduledFunction(ILogger<ScheduledFunction> logger)
        {
            _logger = logger;
        }

        [Function("DailyCleanupTask")]
        public async Task DailyCleanupTask(
            [TimerTrigger("0 0 2 * * *")] // Run daily at 2 AM
            TimerInfo timerInfo,
            FunctionContext context)
        {
            _logger.LogInformation("Daily cleanup task starting at: {DateTime}", DateTime.Now);

            try
            {
                // Simulate cleanup operations
                await Task.Delay(2000);
                
                _logger.LogInformation("Daily cleanup task completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during daily cleanup task");
                throw;
            }
        }

        [Function("HealthCheck")]
        public async Task HealthCheck(
            [TimerTrigger("0 */5 * * * *")] // Run every 5 minutes
            TimerInfo timerInfo,
            FunctionContext context)
        {
            _logger.LogInformation("Health check running at: {DateTime}", DateTime.Now);

            try
            {
                // Simulate health check operations
                await Task.Delay(500);
                
                _logger.LogInformation("Health check completed - System is healthy");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                // Don't re-throw for health checks
            }
        }
    }
}