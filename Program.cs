using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json;

var hubUrl = ""; // Replace with your hub URL
var methodToListen = ""; // Replace with your hub method

var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<ExpectedOject>(methodToListen, (data) =>
{
    Console.WriteLine($"[{DateTime.Now}] Notification received:");
    Console.WriteLine("Message Received: " + JsonConvert.SerializeObject(data));
    // Log other data properties as needed
});

try
{
    Console.WriteLine("Connecting to SignalR hub...");
    await connection.StartAsync();
    Console.WriteLine("Connected!");

    Console.WriteLine($"Listening to method '{methodToListen}'...");
}
catch (Exception ex)
{
    Console.WriteLine($"Error connecting to hub: {ex.Message}");
    return;
}

// Keep the console app running
Console.WriteLine("Press Ctrl+C to exit.");
await Task.Delay(Timeout.Infinite);

// Define the ExpectedObject class
public class ExpectedOject
{
    
}