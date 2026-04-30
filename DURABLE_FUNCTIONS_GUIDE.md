# Azure Durable Functions Guide

This template includes **Azure Durable Functions** orchestration capabilities that enable complex workflows, function chaining, and long-running processes.

## 📋 What's Included

### **Orchestration Patterns**

#### 1. **Function Chaining** (`ProcessOrderWorkflow`)
Sequential execution of activities with error handling:
```
Validate Order → Process Payment → Send Confirmation
```

#### 2. **Fan-Out/Fan-In** (`ProcessBatchWorkflow`) 
Parallel processing of multiple items:
```
Process Item1 ┐
Process Item2 ├── Wait for All → Return Results
Process Item3 ┘
```

#### 3. **Monitor Pattern** (`MonitorJobWorkflow`)
Long-running job status monitoring with timeout:
```
Check Status → Wait 30s → Check Status → ... → Complete/Timeout
```

### **Activity Functions**

| Activity | Purpose | Input | Output |
|----------|---------|--------|--------|
| `ValidateOrder` | Order validation | `OrderData` | `bool` |
| `ProcessPayment` | Payment processing | `OrderData` | `string` |
| `SendConfirmation` | Send notifications | `string` | `Task` |
| `ProcessItem` | Process batch item | `string` | `string` |
| `CheckJobStatus` | Job status check | `string` | `string` |
| `CreateJob` | Create new job | `string` | `string` |
| `CleanupJob` | Resource cleanup | `string` | `Task` |

## 🚀 How to Use Orchestrators

### **1. Starting Orchestrations**

Orchestrations can be started from:
- **HTTP Triggers** (when added)
- **Service Bus Messages** 
- **Timer Functions**
- **Other Functions**

```csharp
[Function("StartOrderProcessing")]
public async Task<string> StartOrderProcessing(
    [ServiceBusTrigger("orders")] string message,
    [DurableClient] DurableTaskClient client)
{
    var orderData = JsonSerializer.Deserialize<OrderData>(message);
    
    var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
        "ProcessOrderWorkflow", 
        orderData);
    
    return instanceId;
}
```

### **2. Monitoring Orchestrations**

Check orchestration status:

```csharp
var status = await client.GetInstanceAsync(instanceId);
Console.WriteLine($"Status: {status.RuntimeStatus}");
```

### **3. External Events** (for Human Interaction Pattern)

Send events to waiting orchestrations:

```csharp
await client.RaiseEventAsync(instanceId, "ApprovalReceived", true);
```

## 🔧 Configuration

### **Required Packages**
```xml
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.DurableTask" Version="1.1.4" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Abstractions" Version="2.2.0" />
```

### **Host Configuration** (`host.json`)
```json
{
  "version": "2.0",
  "functionTimeout": "00:10:00",
  "extensions": {
    "durableTask": {
      "hubName": "MyServiceTaskHub",
      "storageProvider": {
        "connectionName": "AzureWebJobsStorage"
      }
    }
  }
}
```

## 📊 Common Orchestration Scenarios

### **Error Handling & Compensation**
```csharp
try 
{
    await context.CallActivityAsync("ProcessPayment", order);
    await context.CallActivityAsync("ReserveInventory", order);
}
catch (Exception)
{
    // Compensate: Refund payment
    await context.CallActivityAsync("RefundPayment", transactionId);
    throw;
}
```

### **Timeouts & Retries**
```csharp
var timeoutTask = context.CreateTimer(DateTime.UtcNow.AddMinutes(30), CancellationToken.None);
var approvalTask = context.WaitForExternalEventAsync<bool>("Approved");

var winner = await Task.WhenAny(approvalTask, timeoutTask);
if (winner == timeoutTask)
{
    // Handle timeout
}
```

### **Sub-Orchestrators**
```csharp
var result = await context.CallSubOrchestratorAsync<string>(
    "ChildOrchestrator", 
    inputData);
```

## 🧪 Testing Orchestrators

### **Unit Testing Approach**
```csharp
[Fact]
public async Task ProcessOrderWorkflow_ValidOrder_ShouldComplete()
{
    // Arrange
    var context = Substitute.For<TaskOrchestrationContext>();
    var orchestrator = new SimpleOrchestrator(logger);
    
    context.CallActivityAsync<bool>("ValidateOrder", Arg.Any<OrderData>())
           .Returns(Task.FromResult(true));
    
    // Act
    var result = await orchestrator.ProcessOrderWorkflow(context);
    
    // Assert
    result.Should().Contain("completed successfully");
}
```

### **Integration Testing**

For full integration tests, use the Durable Functions Test Framework:

```csharp
var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .Build();

await host.StartAsync();

// Test orchestration end-to-end
```

## 📈 Monitoring & Observability

### **Application Insights Integration**
- Orchestration execution traces
- Activity function duration
- Error rates and exceptions
- Custom telemetry

### **Built-in Status Endpoints**
```
GET /runtime/webhooks/durabletask/instances/{instanceId}
POST /runtime/webhooks/durabletask/instances/{instanceId}/terminate
GET /runtime/webhooks/durabletask/instances/{instanceId}/history
```

## 🔒 Best Practices

### **Do's**
✅ Keep activity functions **idempotent**  
✅ Use **deterministic** code in orchestrators  
✅ Handle **timeouts** and **failures**  
✅ Use **sub-orchestrators** for complex workflows  
✅ Implement **compensation** patterns  

### **Don'ts**
❌ Don't use `DateTime.Now` (use `context.CurrentUtcDateTime`)  
❌ Don't make HTTP calls directly from orchestrators  
❌ Don't use non-deterministic operations  
❌ Don't access external state in orchestrators  

## 📚 Additional Resources

- [Durable Functions Documentation](https://docs.microsoft.com/en-us/azure/azure-functions/durable/)
- [Application Patterns](https://docs.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview#application-patterns)
- [Best Practices](https://docs.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-best-practices)

---

**Next Steps:**
1. Add HTTP triggers to start orchestrations
2. Configure Azure Storage connection strings
3. Deploy to Azure Functions
4. Monitor execution in Application Insights