# MyService Template Solution

A template .NET 8 solution demonstrating a microservice architecture with Web API and Azure Functions, including CI/CD pipelines.

## 🏗️ Solution Structure

```
MyService/
├── src/
│   ├── MyService.Api/                 # Web API project
│   ├── MyService.Functions/           # Azure Functions project  
│   ├── MyService.Api.Test/           # API unit tests
│   ├── MyService.Functions.Test/     # Functions unit tests
│   ├── MyService.Endpoint.Test/      # Integration tests
│   └── MyService.E2E.Test/           # End-to-end tests
├── build/                            # Build scripts and CI/CD
│   ├── BuildApi.ps1                  # API build script
│   ├── BuildFunctions.ps1            # Functions build script
│   └── build.yaml                    # Main build pipeline
├── deploy/                           # Deployment configurations
│   ├── build-and-deploy-app.yml      # API deployment pipeline
│   ├── build-and-deploy-func.yml     # Functions deployment pipeline
│   └── stages/                       # Environment-specific deployments
└── nuget.config                      # NuGet configuration
```

## 🚀 Components

### Web API (MyService.Api)
- **Framework**: .NET 8 Web API
- **Features**: 
  - RESTful Products API
  - Swagger/OpenAPI documentation
  - Exception middleware
  - Application Insights integration
  - Dependency injection

### Azure Functions (MyService.Functions)
- **Framework**: .NET 8 Isolated Functions
- **Triggers**:
  - Service Bus queue/topic triggers
  - Blob storage triggers
  - Timer triggers (scheduled tasks)

## 🛠️ Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code
- Azure Functions Core Tools (for local Functions development)
- Docker (optional, for containerized development)

### Local Development

1. **Clone and restore packages**:
   ```bash
   dotnet restore src/MyService.sln
   ```

2. **Run the API**:
   ```bash
   cd src/MyService.Api
   dotnet run
   ```
   API will be available at: `https://localhost:7001`

3. **Run Functions locally**:
   ```bash
   cd src/MyService.Functions
   func start
   ```

4. **Run tests**:
   ```bash
   dotnet test src/MyService.sln
   ```

### Build Scripts

- **Build API**: `./build/BuildApi.ps1 -Test -Publish`
- **Build Functions**: `./build/BuildFunctions.ps1 -Test -Publish`

## 🔄 CI/CD Pipeline

### Pipeline Structure
```
Build → DEV → TEST → UAT → STAGING → PROD
```

### Environment Configuration
- **DEV**: Development environment (East US)
- **TEST**: Testing environment (East US) 
- **UAT**: User acceptance testing (East US)
- **STAGING**: Pre-production (East US + West US 2)
- **PROD**: Production (East US + West US 2)

### Pipeline Files
- `build/build.yaml` - Main build pipeline
- `deploy/build-and-deploy-app.yml` - API deployment
- `deploy/build-and-deploy-func.yml` - Functions deployment
- `deploy/stages/` - Environment-specific configurations

## 📋 API Endpoints

### Products API
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

## ⚙️ Configuration

### API Configuration (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "..."
  },
  "Azure": {
    "StorageAccount": {
      "ConnectionString": "..."
    },
    "ServiceBus": {
      "ConnectionString": "..."
    }
  }
}
```

### Functions Configuration (local.settings.json)
```json
{
  "Values": {
    "AzureWebJobsStorage": "...",
    "ServiceBusConnection": "...",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

## 🧪 Testing

### Test Projects
- **Unit Tests**: Test business logic in isolation
- **Integration Tests**: Test API endpoints with test server
- **End-to-End Tests**: Test complete workflows

### Running Tests
```bash
# All tests
dotnet test

# Specific project
dotnet test src/MyService.Api.Test

# With coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🏗️ Architecture Patterns

### API Architecture
- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic implementation
- **Models**: Request/response DTOs
- **Middleware**: Cross-cutting concerns (exception handling)
- **Extensions**: Service registration and configuration

### Functions Architecture
- **Triggers**: Event-driven function execution
- **Services**: Shared business logic
- **Dependency Injection**: Service registration and lifetime management

## 📦 Dependencies

### Key NuGet Packages
- **Microsoft.AspNetCore.OpenApi** - OpenAPI/Swagger
- **Microsoft.Azure.Functions.Worker** - Functions runtime
- **Azure.Storage.Blobs** - Blob storage client
- **Azure.Messaging.ServiceBus** - Service Bus client
- **Microsoft.ApplicationInsights** - Application monitoring
- **FluentAssertions** - Test assertions
- **NSubstitute** - Mocking framework

## 🚀 Deployment

### Azure Resources Required
- **App Service** - Host the Web API
- **Function App** - Host Azure Functions
- **Storage Account** - Blob triggers and function storage
- **Service Bus** - Message queuing
- **Application Insights** - Monitoring and telemetry

### Infrastructure as Code
The solution is designed to work with Azure DevOps pipelines and can be extended with:
- ARM templates
- Bicep files
- Terraform configurations

## 📖 Learning Resources

This template demonstrates:
- **Microservice Architecture** patterns
- **Clean Architecture** principles
- **CI/CD Pipeline** best practices
- **Azure Services** integration
- **Testing Strategies** (unit, integration, E2E)
- **.NET 8** latest features
- **DevOps** automation

## 🤝 Contributing

This is a learning template. Feel free to:
1. Fork the repository
2. Experiment with different patterns
3. Add new features
4. Extend the CI/CD pipeline
5. Add more Azure services integration

## 📝 License

This template is provided for educational purposes. Modify and use as needed for your learning and projects.