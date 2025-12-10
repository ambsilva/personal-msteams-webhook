using System.Net.Http;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        // Replace with your actual webhook URL from Teams
        string webhookUrl = "YOUR_WEBHOOK_URL_HERE";
        
        // Create the message payload using Adaptive Card format
        var message = new
        {
            type = "message",
            attachments = new[]
            {
                new
                {
                    contentType = "application/vnd.microsoft.card.adaptive",
                    content = new
                    {
                        type = "AdaptiveCard",
                        body = new object[]
                        {
                            new
                            {
                                type = "TextBlock",
                                text = "Hello from .NET!",
                                size = "Large",
                                weight = "Bolder"
                            },
                            new
                            {
                                type = "TextBlock",
                                text = "This is a test message to Microsoft Teams using Adaptive Cards.",
                                wrap = true
                            }
                        },
                        schema = "http://adaptivecards.io/schemas/adaptive-card.json",
                        version = "1.4"
                    }
                }
            }
        };
        
        // Send the message
        await SendTeamsMessage(webhookUrl, message);
        Console.WriteLine("Message sent to Teams!");
    }
    
    static async Task SendTeamsMessage(string webhookUrl, object message)
    {
        using var httpClient = new HttpClient();
        var jsonContent = JsonSerializer.Serialize(message);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        
        var response = await httpClient.PostAsync(webhookUrl, content);
        response.EnsureSuccessStatusCode();
    }
}
