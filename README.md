# SignalR Real-Time Notification Listener

A lightweight .NET 9 console application that connects to SignalR hubs to listen for real-time notifications and display them in formatted JSON.

## 🚀 Features

- **Real-time Monitoring**: Connect to any SignalR hub and receive live notifications
- **Flexible Configuration**: Easily configure hub URL and method names
- **Automatic Reconnection**: Built-in reconnection for reliable connections
- **JSON Formatting**: Beautifully formatted JSON output for easy reading
- **Cross-Platform**: Runs on Windows, macOS, and Linux
- **Simple Setup**: Minimal dependencies and easy configuration

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A running SignalR hub to connect to

## 🛠️ Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/davideshett/signalr-notification-listener.git
   cd signalr-notification-listener

2. **Restore dependencies**
   ```bash
   dotnet restore
   
## ⚙️ Configuration
Edit Program.cs with your specific SignalR hub details:
```
var hubUrl = "https://your-app.com/notificationHub";  // Your SignalR hub URL
var methodToListen = "ReceiveNotification";           // The method name to listen for
```
Update the `ExpectedObject` class to match your message format, example:
```
public class ExpectedObject
{
    public string MessageType { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public int Priority { get; set; }
    // Add other properties based on your hub's message format
}
```
## 🚀 Usage
***Basic Usage***
```
dotnet run
```

***Build and Run***
```
dotnet build
dotnet run
```

## 📊 Example Output
```
Connecting to SignalR hub...
Connected!
Listening to method 'ReceiveNotification'...
Press Ctrl+C to exit.

[2024-01-15 14:30:25] Notification received:
Message Received: {
  "MessageType": "Alert",
  "Content": "Server restarted",
  "Timestamp": "2024-01-15T14:30:25Z",
  "Priority": 1
}

[2024-01-15 14:31:10] Notification received:
Message Received: {
  "MessageType": "Info",
  "Content": "User logged in",
  "Timestamp": "2024-01-15T14:31:10Z",
  "Priority": 3
}
```
