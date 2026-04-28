await using var client = new ServiceBusClient(connectionString);
var receiver = client.CreateReceiver("queue-name");

long? sequence = null;

while (true)
{
    IReadOnlyList<ServiceBusReceivedMessage> messages =
        await receiver.PeekMessagesAsync(maxMessages: 100, fromSequenceNumber: sequence);

    if (messages.Count == 0)
        break;

    foreach (var msg in messages)
    {
        var body = msg.Body.ToString();

        if (body.Contains("specific-event-id-or-text"))
        {
            Console.WriteLine($"Found message:");
            Console.WriteLine($"Sequence: {msg.SequenceNumber}");
            Console.WriteLine($"MessageId: {msg.MessageId}");
            Console.WriteLine(body);
        }

        sequence = msg.SequenceNumber + 1;
    }
}
