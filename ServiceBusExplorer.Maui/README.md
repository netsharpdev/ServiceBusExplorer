# Service Bus Explorer MAUI

This is a .NET MAUI port of the popular Service Bus Explorer Windows Forms application. The Service Bus Explorer allows users to connect to Azure Service Bus namespaces and manage messaging entities such as queues, topics, subscriptions, event hubs, notification hubs, and relay services.

## Features

- **Cross-Platform**: Runs on Windows, macOS, iOS, and Android
- **Modern UI**: Built with .NET MAUI and follows modern design principles
- **MVVM Architecture**: Clean separation of concerns using the MVVM pattern
- **Service Bus Management**: Create, view, and manage Service Bus entities
- **Connection Management**: Store and manage multiple connection strings
- **Message Operations**: Send and receive messages from queues and topics
- **Event Hub Support**: Manage Event Hubs and process events
- **Notification Hub Support**: Manage push notification configurations
- **Relay Services**: Manage WCF Relay services

## Architecture

The application follows the MVVM (Model-View-ViewModel) pattern and uses dependency injection for service management:

### Project Structure

```
ServiceBusExplorer.Maui/
├── Views/                  # XAML pages and code-behind
├── ViewModels/            # View models implementing business logic
├── Services/              # Service interfaces and implementations
├── Converters/            # Value converters for XAML binding
├── Resources/             # Application resources (styles, colors, images)
├── Platforms/             # Platform-specific code
└── Models/                # Data models
```

### Key Services

- **IServiceBusService**: Manages Service Bus operations (queues, topics, subscriptions)
- **IEventHubService**: Manages Event Hub operations
- **INotificationHubService**: Manages Notification Hub operations
- **IRelayService**: Manages Relay service operations
- **IConfigurationService**: Manages application settings and connection strings
- **ILogService**: Provides logging functionality

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 17.8+ with MAUI workload installed
- Azure Service Bus namespace (for testing)

### Building the Application

1. Clone the repository
2. Open `ServiceBusExplorer.Maui.sln` in Visual Studio
3. Restore NuGet packages
4. Build the solution

### Running the Application

1. Set `ServiceBusExplorer.Maui` as the startup project
2. Select your target platform (Windows, Android, iOS, macOS)
3. Press F5 to run

## Usage

### Connecting to Service Bus

1. Launch the application
2. Navigate to the Connection page
3. Enter your Azure Service Bus connection string
4. Click "Connect" to establish the connection
5. Optionally save the connection string with a friendly name for future use

### Managing Queues

1. Ensure you're connected to a Service Bus namespace
2. Navigate to the Queues page
3. Click "Refresh" to load existing queues
4. Use "Create Queue" to add new queues
5. Select a queue to view details or delete it

### Managing Topics and Subscriptions

Similar workflows are available for topics and subscriptions through their respective pages.

## Current Status

This is an initial port of the Service Bus Explorer to MAUI. The following features are implemented:

✅ **Completed:**
- Basic MAUI project structure
- Navigation and shell implementation
- Connection management
- Service architecture with dependency injection
- Basic queue management UI
- Logging service
- Configuration service

🚧 **In Progress:**
- Full Service Bus operations implementation
- Event Hub integration
- Notification Hub integration
- Relay service integration
- Message sending/receiving functionality

📋 **Planned:**
- Advanced queue/topic management features
- Message browsing and manipulation
- Import/export functionality
- Performance monitoring
- Advanced filtering and search
- Offline capabilities

## Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

## License

This project is licensed under the Apache License 2.0 - see the LICENSE.txt file for details.

## Acknowledgments

- Original Service Bus Explorer by Paolo Salvatori
- Contributors to the original Windows Forms version
- .NET MAUI team for the cross-platform framework