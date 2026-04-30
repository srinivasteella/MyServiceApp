using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;

namespace MyService.Functions;

/// <summary>
/// Simple Durable Functions orchestrator demonstrating basic patterns
/// </summary>
public class SimpleOrchestrator
{
    private readonly ILogger<SimpleOrchestrator> _logger;

    public SimpleOrchestrator(ILogger<SimpleOrchestrator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Simple orchestrator function - demonstrates function chaining pattern
    /// </summary>
    [Function(nameof(ProcessOrderWorkflow))]
    public async Task<string> ProcessOrderWorkflow([OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var orderData = context.GetInput<OrderData>() ?? new OrderData { OrderId = "DEFAULT", Amount = 100 };

        _logger.LogInformation($"Starting order processing for {orderData.OrderId}");

        try
        {
            // Step 1: Validate order
            var isValid = await context.CallActivityAsync<bool>("ValidateOrder", orderData);
            if (!isValid)
            {
                return $"Order {orderData.OrderId} validation failed";
            }

            // Step 2: Process payment
            var paymentResult = await context.CallActivityAsync<string>("ProcessPayment", orderData);
            
            // Step 3: Send confirmation
            await context.CallActivityAsync("SendConfirmation", $"Order {orderData.OrderId} - {paymentResult}");

            _logger.LogInformation($"Order {orderData.OrderId} processed successfully");
            return $"Order {orderData.OrderId} completed successfully";
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing order {orderData.OrderId}: {ex.Message}");
            return $"Order {orderData.OrderId} failed: {ex.Message}";
        }
    }

    /// <summary>
    /// Fan-out/Fan-in orchestrator - processes multiple items in parallel
    /// </summary>
    [Function(nameof(ProcessBatchWorkflow))]
    public async Task<string[]> ProcessBatchWorkflow([OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var batchData = context.GetInput<BatchData>() ?? new BatchData { Items = new[] { "Item1", "Item2", "Item3" } };

        _logger.LogInformation($"Processing batch of {batchData.Items.Length} items");

        // Fan-out: Start parallel tasks
        var tasks = batchData.Items
            .Select(item => context.CallActivityAsync<string>("ProcessItem", item))
            .ToArray();

        // Fan-in: Wait for all to complete
        var results = await Task.WhenAll(tasks);
        
        _logger.LogInformation($"Batch processing completed. {results.Length} items processed");
        return results;
    }

    /// <summary>
    /// Monitor pattern - demonstrates long-running monitoring
    /// </summary>
    [Function(nameof(MonitorJobWorkflow))]
    public async Task<string> MonitorJobWorkflow([OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var jobData = context.GetInput<JobData>() ?? new JobData { JobId = "DEFAULT", MaxMinutes = 2 };
        
        var endTime = context.CurrentUtcDateTime.AddMinutes(jobData.MaxMinutes);
        _logger.LogInformation($"Starting to monitor job {jobData.JobId} until {endTime}");

        while (context.CurrentUtcDateTime < endTime)
        {
            var status = await context.CallActivityAsync<string>("CheckJobStatus", jobData.JobId);
            _logger.LogInformation($"Job {jobData.JobId} status: {status}");

            if (status == "Completed")
            {
                return $"Job {jobData.JobId} completed successfully";
            }

            if (status == "Failed")
            {
                return $"Job {jobData.JobId} failed";
            }

            // Wait 30 seconds before next check
            var nextCheck = context.CurrentUtcDateTime.AddSeconds(30);
            await context.CreateTimer(nextCheck, CancellationToken.None);
        }

        return $"Job {jobData.JobId} monitoring timed out";
    }
}

// Simple data models
public class OrderData
{
    public string OrderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
}

public class BatchData
{
    public string[] Items { get; set; } = Array.Empty<string>();
}

public class JobData
{
    public string JobId { get; set; } = string.Empty;
    public int MaxMinutes { get; set; } = 5;
}