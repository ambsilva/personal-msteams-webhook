# Teams Webhook Sender

A .NET C# console application for sending messages to Microsoft Teams channels via Incoming Webhooks.

## Setup

1. **Create an Incoming Webhook in Teams:**
   - Go to your Teams channel
   - Click on "..." (More options) → Connectors → Incoming Webhook
   - Configure the webhook and copy the URL

2. **Update the webhook URL:**
   - Open `Program.cs`
   - Replace `YOUR_WEBHOOK_URL_HERE` with your actual webhook URL

3. **Run the application:**
   ```bash
   dotnet run
   ```

## Customizing Messages

The application uses Adaptive Cards for rich message formatting. You can customize the card content:

```csharp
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
                        text = "Your Title",
                        size = "Large",
                        weight = "Bolder"
                    },
                    new
                    {
                        type = "TextBlock",
                        text = "Your message content here",
                        wrap = true
                    }
                },
                schema = "http://adaptivecards.io/schemas/adaptive-card.json",
                version = "1.4"
            }
        }
    }
};
```

### Additional Elements

You can add more elements to the `body` array:
- **Images**: `{ type = "Image", url = "https://..." }`
- **Facts**: `{ type = "FactSet", facts = new[] { ... } }`
- **Actions**: Add `actions` property with buttons

For more advanced formatting, see:
- [Adaptive Cards Designer](https://adaptivecards.io/designer/)
- [Microsoft Teams Adaptive Cards Reference](https://learn.microsoft.com/en-us/microsoftteams/platform/task-modules-and-cards/cards/cards-reference#adaptive-card)
