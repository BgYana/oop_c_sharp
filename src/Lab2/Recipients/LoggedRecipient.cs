using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Logger;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class LoggedRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly ILogger _logger;

    public LoggedRecipient(IRecipient recipient, ILogger logger)
    {
        _recipient = recipient;
        _logger = logger;
    }

    public void ReceiveMessage(Message message)
    {
        _recipient.ReceiveMessage(message);
        _logger.Log($"{message.Header.Title}\n{message.Body.Text}");
    }
}