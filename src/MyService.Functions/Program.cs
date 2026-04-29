using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        
        // Add custom services
        services.AddScoped<IMessageProcessor, MessageProcessor>();
        services.AddScoped<IStorageService, StorageService>();
    })
    .ConfigureLogging(logging =>
    {
        logging.AddConsole();
    })
    .Build();

host.Run();

public interface IMessageProcessor
{
    Task ProcessMessageAsync(string message);
}

public class MessageProcessor : IMessageProcessor
{
    private readonly ILogger<MessageProcessor> _logger;

    public MessageProcessor(ILogger<MessageProcessor> logger)
    {
        _logger = logger;
    }

    public async Task ProcessMessageAsync(string message)
    {
        _logger.LogInformation("Processing message: {Message}", message);
        
        // Simulate processing
        await Task.Delay(1000);
        
        _logger.LogInformation("Message processed successfully");
    }
}

public interface IStorageService
{
    Task ProcessBlobAsync(string blobName);
}

public class StorageService : IStorageService
{
    private readonly ILogger<StorageService> _logger;

    public StorageService(ILogger<StorageService> logger)
    {
        _logger = logger;
    }

    public async Task ProcessBlobAsync(string blobName)
    {
        _logger.LogInformation("Processing blob: {BlobName}", blobName);
        
        // Simulate processing
        await Task.Delay(500);
        
        _logger.LogInformation("Blob processed successfully");
    }
}