using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyService.Functions
{
    public class StorageFunction
    {
        private readonly ILogger<StorageFunction> _logger;
        private readonly IStorageService _storageService;

        public StorageFunction(ILogger<StorageFunction> logger, IStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }

        [Function("ProcessBlobUpload")]
        public async Task ProcessBlobUpload(
            [BlobTrigger("uploads/{name}", Connection = "AzureWebJobsStorage")] 
            Stream blobStream,
            string name,
            FunctionContext context)
        {
            _logger.LogInformation("Blob trigger function processing blob: {BlobName}, Size: {Size} bytes", name, blobStream.Length);

            try
            {
                await _storageService.ProcessBlobAsync(name);
                _logger.LogInformation("Blob processing completed successfully for: {BlobName}", name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing blob: {BlobName}", name);
                throw;
            }
        }
    }
}