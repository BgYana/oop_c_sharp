using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.UserMessageStorages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public class User : IRecipient
{
    private readonly IUserMessageStorage _userMessageStorage;

    public User(IUserMessageStorage userMessageStorage)
    {
        _userMessageStorage = userMessageStorage;
    }

    public User()
    {
        _userMessageStorage = new UserMessageStorage();
    }

    public void ReceiveMessage(Message message)
    {
        _userMessageStorage.AddMessage(message);
    }

    public IReadOnlyList<UserMessage> ShowMessages()
    {
        return _userMessageStorage.ShowMessages();
    }

    public void MarkAsRead(MessageId messageId)
    {
        IReadOnlyList<UserMessage> messages = _userMessageStorage.ShowMessages();
        UserMessage? userMessage = messages.FirstOrDefault(m => m.MessageId == messageId);

        if (userMessage == null)
        {
            throw new MessageNotFoundException($"Message with id {messageId.Id} not found");
        }

        if (userMessage.Status == MessageStatus.Read)
        {
            throw new ReadingMessageException($"Message with id {messageId.Id} has already been read");
        }

        userMessage.MarkAsRead();
    }
}