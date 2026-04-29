using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyService.Functions
{
    public class MessageProcessorFunction
    {
        private readonly ILogger<MessageProcessorFunction> _logger;
        private readonly IMessageProcessor _messageProcessor;

        public MessageProcessorFunction(ILogger<MessageProcessorFunction> logger, IMessageProcessor messageProcessor)
        {
            _logger = logger;
            _messageProcessor = messageProcessor;
        }

        [Function("ProcessServiceBusMessage")]
        public async Task ProcessServiceBusMessage(
            [ServiceBusTrigger("myservice-queue", Connection = "ServiceBusConnection")] 
            string message,
            FunctionContext context)
        {
            _logger.LogInformation("ServiceBus queue trigger function processing message: {Message}", message);

            try
            {
                await _messageProcessor.ProcessMessageAsync(message);
                _logger.LogInformation("Message processing completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message: {Message}", message);
                throw; // Re-throw to trigger retry logic
            }
        }

        [Function("ProcessServiceBusTopic")]
        public async Task ProcessServiceBusTopic(
            [ServiceBusTrigger("myservice-topic", "myservice-subscription", Connection = "ServiceBusConnection")] 
            string message,
            FunctionContext context)
        {
            _logger.LogInformation("ServiceBus topic trigger function processing message: {Message}", message);

            try
            {
                await _messageProcessor.ProcessMessageAsync(message);
                _logger.LogInformation("Topic message processing completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing topic message: {Message}", message);
                throw; // Re-throw to trigger retry logic
            }
        }
    }
}