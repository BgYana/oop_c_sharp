using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserMessageStorages;

public class UserMessageStorage : IUserMessageStorage
{
    private readonly List<UserMessage> _receivedMessages = [];
    private long _currentMessageId = 0;

    public void AddMessage(Message message)
    {
        var userMessage = new UserMessage(message, new MessageId(_currentMessageId++));
        _receivedMessages.Add(userMessage);
    }

    public IReadOnlyList<UserMessage> ShowMessages()
    {
        return _receivedMessages;
    }
}