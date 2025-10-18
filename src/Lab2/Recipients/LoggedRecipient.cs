using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients.Logger;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class LoggedRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly IMessageLogger _messageLogger;

    public LoggedRecipient(IRecipient recipient, IMessageLogger messageLogger)
    {
        _recipient = recipient;
        _messageLogger = messageLogger;
    }

    public void ReceiveMessage(Message message)
    {
            _recipient.ReceiveMessage(message);
            _messageLogger.Log(message);
    }
}