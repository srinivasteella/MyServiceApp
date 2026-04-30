using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyService.Functions;

/// <summary>
/// Simple activity functions for the orchestrators
/// </summary>
public class SimpleActivities
{
    private readonly ILogger<SimpleActivities> _logger;
    private static readonly Dictionary<string, string> _jobStatuses = new();

    public SimpleActivities(ILogger<SimpleActivities> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validates an order
    /// </summary>
    [Function("ValidateOrder")]
    public async Task<bool> ValidateOrder([ActivityTrigger] OrderData order)
    {
        _logger.LogInformation($"Validating order {order.OrderId}");
        
        // Simulate validation
        await Task.Delay(100);
        
        // Simple validation rules
        var isValid = !string.IsNullOrEmpty(order.OrderId) && order.Amount > 0;
        
        _logger.LogInformation($"Order {order.OrderId} validation result: {isValid}");
        return isValid;
    }

    /// <summary>
    /// Processes payment for an order
    /// </summary>
    [Function("ProcessPayment")]
    public async Task<string> ProcessPayment([ActivityTrigger] OrderData order)
    {
        _logger.LogInformation($"Processing payment for order {order.OrderId}, amount: ${order.Amount}");
        
        // Simulate payment processing
        await Task.Delay(300);
        
        // Simulate 90% success rate
        var random = new Random();
        var success = random.NextDouble() > 0.1;
        
        var result = success ? 
            $"Payment of ${order.Amount} processed successfully" : 
            "Payment declined";
        
        _logger.LogInformation($"Payment result for order {order.OrderId}: {result}");
        
        if (!success)
        {
            throw new InvalidOperationException("Payment was declined");
        }
        
        return result;
    }

    /// <summary>
    /// Sends order confirmation
    /// </summary>
    [Function("SendConfirmation")]
    public async Task SendConfirmation([ActivityTrigger] string message)
    {
        _logger.LogInformation($"Sending confirmation: {message}");
        
        // Simulate sending confirmation
        await Task.Delay(200);
        
        _logger.LogInformation("Confirmation sent successfully");
    }

    /// <summary>
    /// Processes an individual item in a batch
    /// </summary>
    [Function("ProcessItem")]
    public async Task<string> ProcessItem([ActivityTrigger] string item)
    {
        _logger.LogInformation($"Processing item: {item}");
        
        // Simulate item processing
        await Task.Delay(Random.Shared.Next(100, 500));
        
        var result = $"Processed {item} at {DateTime.UtcNow:HH:mm:ss}";
        _logger.LogInformation(result);
        
        return result;
    }

    /// <summary>
    /// Checks the status of a job
    /// </summary>
    [Function("CheckJobStatus")]
    public async Task<string> CheckJobStatus([ActivityTrigger] string jobId)
    {
        _logger.LogInformation($"Checking status of job {jobId}");
        
        // Simulate status check
        await Task.Delay(100);
        
        // Initialize job if not exists
        if (!_jobStatuses.ContainsKey(jobId))
        {
            _jobStatuses[jobId] = "Running";
        }

        var currentStatus = _jobStatuses[jobId];
        
        // Simulate job progress (20% chance to complete, 5% chance to fail each check)
        if (currentStatus == "Running")
        {
            var random = new Random();
            var outcome = random.NextDouble();
            
            if (outcome < 0.05) // 5% chance to fail
            {
                _jobStatuses[jobId] = "Failed";
                currentStatus = "Failed";
            }
            else if (outcome < 0.25) // 20% chance to complete
            {
                _jobStatuses[jobId] = "Completed";
                currentStatus = "Completed";
            }
            // Otherwise stays "Running"
        }
        
        _logger.LogInformation($"Job {jobId} status: {currentStatus}");
        return currentStatus;
    }

    /// <summary>
    /// Creates a new job for monitoring
    /// </summary>
    [Function("CreateJob")]
    public async Task<string> CreateJob([ActivityTrigger] string jobType)
    {
        var jobId = Guid.NewGuid().ToString("N")[..8]; // Short job ID
        _logger.LogInformation($"Creating job {jobId} of type {jobType}");
        
        // Simulate job creation
        await Task.Delay(100);
        
        _jobStatuses[jobId] = "Running";
        
        _logger.LogInformation($"Job {jobId} created successfully");
        return jobId;
    }

    /// <summary>
    /// Performs cleanup after job completion
    /// </summary>
    [Function("CleanupJob")]
    public async Task CleanupJob([ActivityTrigger] string jobId)
    {
        _logger.LogInformation($"Cleaning up job {jobId}");
        
        // Simulate cleanup
        await Task.Delay(50);
        
        // Remove from tracking
        _jobStatuses.Remove(jobId);
        
        _logger.LogInformation($"Job {jobId} cleanup completed");
    }
}