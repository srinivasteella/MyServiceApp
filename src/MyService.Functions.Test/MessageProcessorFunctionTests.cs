using FluentAssertions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using MyService.Functions;
using NSubstitute;
using Xunit;

namespace MyService.Functions.Test
{
    public class MessageProcessorFunctionTests
    {
        private readonly MessageProcessorFunction _function;
        private readonly ILogger<MessageProcessorFunction> _logger;
        private readonly IMessageProcessor _messageProcessor;
        private readonly FunctionContext _context;

        public MessageProcessorFunctionTests()
        {
            _logger = Substitute.For<ILogger<MessageProcessorFunction>>();
            _messageProcessor = Substitute.For<IMessageProcessor>();
            _context = Substitute.For<FunctionContext>();
            _function = new MessageProcessorFunction(_logger, _messageProcessor);
        }

        [Fact]
        public async Task ProcessServiceBusMessage_ShouldCallMessageProcessor()
        {
            // Arrange
            var message = "Test message";

            // Act
            await _function.ProcessServiceBusMessage(message, _context);

            // Assert
            await _messageProcessor.Received(1).ProcessMessageAsync(message);
        }

        [Fact]
        public async Task ProcessServiceBusMessage_WhenProcessorThrows_ShouldRethrow()
        {
            // Arrange
            var message = "Test message";
            var expectedException = new InvalidOperationException("Test exception");
            _messageProcessor.When(x => x.ProcessMessageAsync(message)).Do(x => throw expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _function.ProcessServiceBusMessage(message, _context));
            
            exception.Should().Be(expectedException);
        }

        [Fact]
        public async Task ProcessServiceBusTopic_ShouldCallMessageProcessor()
        {
            // Arrange
            var message = "Test topic message";

            // Act
            await _function.ProcessServiceBusTopic(message, _context);

            // Assert
            await _messageProcessor.Received(1).ProcessMessageAsync(message);
        }
    }
}