using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

string token = Environment.GetEnvironmentVariable("USER_TOKEN")
    ?? throw new Exception("USER_TOKEN is missing!");

using var client = new ClientWebSocket();

try
{
    await client.ConnectAsync(
        new Uri($"ws://localhost:5000/ws?access_token={token}"),
        CancellationToken.None);

    Console.WriteLine("Connected to WebSocket!");

    var subscription = JsonSerializer.Serialize(new
    {
        action = "subscribe",
        resourceId = "4274-R1"
    });

    var bytes = Encoding.UTF8.GetBytes(subscription);

    await client.SendAsync(
        new ArraySegment<byte>(bytes),
        WebSocketMessageType.Text,
        true,
        CancellationToken.None);

    Console.WriteLine("Subscription request sent!");

    var buffer = new byte[4096];

    while (client.State == WebSocketState.Open)
    {
        var result = await client.ReceiveAsync(
            new ArraySegment<byte>(buffer),
            CancellationToken.None);

        if (result.MessageType == WebSocketMessageType.Close)
            break;

        string message = Encoding.UTF8.GetString(
            buffer, 0, result.Count);

        Console.WriteLine("Message received:");
        Console.WriteLine(message);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}