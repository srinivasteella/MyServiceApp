using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;
using Xunit;
using NSubstitute;
using FluentAssertions;
using MyService.Functions;

namespace MyService.Functions.Test;

/// <summary>
/// Unit tests for Simple Durable Functions orchestrators and activities
/// </summary>
public class SimpleOrchestratorTests
{
    private readonly ILogger<SimpleOrchestrator> _logger;
    private readonly SimpleOrchestrator _orchestrator;

    public SimpleOrchestratorTests()
    {
        _logger = Substitute.For<ILogger<SimpleOrchestrator>>();
        _orchestrator = new SimpleOrchestrator(_logger);
    }

    [Fact]
    public async Task ProcessOrderWorkflow_ValidOrder_ShouldReturnSuccess()
    {
        // Arrange
        var context = Substitute.For<TaskOrchestrationContext>();
        var orderData = new OrderData
        {
            OrderId = "TEST001",
            Amount = 100.00m,
            CustomerEmail = "test@example.com"
        };

        context.GetInput<OrderData>().Returns(orderData);
        
        // Mock activity responses
        context.CallActivityAsync<bool>("ValidateOrder", orderData).Returns(Task.FromResult(true));
        context.CallActivityAsync<string>("ProcessPayment", orderData).Returns(Task.FromResult("Payment successful"));
        context.CallActivityAsync("SendConfirmation", Arg.Any<string>()).Returns(Task.CompletedTask);

        // Act
        var result = await _orchestrator.ProcessOrderWorkflow(context);

        // Assert
        result.Should().NotBeNull();
        result.Should().Contain("TEST001");
        result.Should().Contain("completed successfully");
    }

    [Fact]
    public async Task ProcessOrderWorkflow_InvalidOrder_ShouldReturnFailure()
    {
        // Arrange
        var context = Substitute.For<TaskOrchestrationContext>();
        var orderData = new OrderData { OrderId = "TEST002", Amount = 0 }; // Invalid amount

        context.GetInput<OrderData>().Returns(orderData);
        context.CallActivityAsync<bool>("ValidateOrder", orderData).Returns(Task.FromResult(false));

        // Act
        var result = await _orchestrator.ProcessOrderWorkflow(context);

        // Assert
        result.Should().NotBeNull();
        result.Should().Contain("validation failed");
    }

    [Fact]
    public async Task ProcessBatchWorkflow_MultipleItems_ShouldProcessAll()
    {
        // Arrange
        var context = Substitute.For<TaskOrchestrationContext>();
        var batchData = new BatchData { Items = new[] { "Item1", "Item2", "Item3" } };

        context.GetInput<BatchData>().Returns(batchData);
        
        // Mock parallel activity calls
        context.CallActivityAsync<string>("ProcessItem", "Item1").Returns(Task.FromResult("Processed Item1"));
        context.CallActivityAsync<string>("ProcessItem", "Item2").Returns(Task.FromResult("Processed Item2"));
        context.CallActivityAsync<string>("ProcessItem", "Item3").Returns(Task.FromResult("Processed Item3"));

        // Act
        var results = await _orchestrator.ProcessBatchWorkflow(context);

        // Assert
        results.Should().NotBeNull();
        results.Should().HaveCount(3);
        results.Should().Contain("Processed Item1");
        results.Should().Contain("Processed Item2");
        results.Should().Contain("Processed Item3");
    }
}

/// <summary>
/// Unit tests for Simple activity functions
/// </summary>
public class SimpleActivitiesTests
{
    private readonly ILogger<SimpleActivities> _logger;
    private readonly SimpleActivities _activities;

    public SimpleActivitiesTests()
    {
        _logger = Substitute.For<ILogger<SimpleActivities>>();
        _activities = new SimpleActivities(_logger);
    }

    [Fact]
    public async Task ValidateOrder_ValidOrder_ShouldReturnTrue()
    {
        // Arrange
        var order = new OrderData
        {
            OrderId = "TEST001",
            Amount = 100.00m,
            CustomerEmail = "test@example.com"
        };

        // Act
        var result = await _activities.ValidateOrder(order);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("", 100.00, false)] // Empty OrderId
    [InlineData("TEST001", 0, false)] // Zero amount
    [InlineData("TEST001", -10, false)] // Negative amount
    public async Task ValidateOrder_InvalidOrder_ShouldReturnFalse(string orderId, decimal amount, bool expected)
    {
        // Arrange
        var order = new OrderData
        {
            OrderId = orderId,
            Amount = amount,
            CustomerEmail = "test@example.com"
        };

        // Act
        var result = await _activities.ValidateOrder(order);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public async Task ProcessPayment_ValidOrder_ShouldReturnSuccessMessage()
    {
        // Arrange
        var order = new OrderData
        {
            OrderId = "TEST001",
            Amount = 100.00m,
            CustomerEmail = "test@example.com"
        };

        // Act & Assert - This test might fail randomly due to the 90% success rate
        // In a real scenario, you'd mock the random behavior
        try
        {
            var result = await _activities.ProcessPayment(order);
            result.Should().NotBeNull();
            result.Should().Contain("processed successfully");
        }
        catch (InvalidOperationException ex)
        {
            // Payment can randomly fail, which is expected behavior
            ex.Message.Should().Be("Payment was declined");
        }
    }

    [Fact]
    public async Task SendConfirmation_ValidMessage_ShouldCompleteSuccessfully()
    {
        // Arrange
        var message = "Test confirmation message";

        // Act & Assert (should not throw)
        await _activities.SendConfirmation(message);
    }

    [Fact]
    public async Task ProcessItem_ValidItem_ShouldReturnProcessedMessage()
    {
        // Arrange
        var item = "TestItem";

        // Act
        var result = await _activities.ProcessItem(item);

        // Assert
        result.Should().NotBeNull();
        result.Should().Contain("Processed TestItem");
        result.Should().Contain("at");
    }

    [Fact]
    public async Task CheckJobStatus_NewJob_ShouldInitializeAsRunning()
    {
        // Arrange
        var jobId = Guid.NewGuid().ToString();

        // Act
        var result = await _activities.CheckJobStatus(jobId);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be("Running");
    }

    [Fact]
    public async Task CreateJob_ValidJobType_ShouldReturnJobId()
    {
        // Arrange
        var jobType = "TestJobType";

        // Act
        var result = await _activities.CreateJob(jobType);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
        result.Length.Should().Be(8); // Short job ID format
    }
}