using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserMessageStorages;

public class UserMessage(Message message, MessageId messageId)
{
    public Message Message { get; } = message;

    public MessageId MessageId { get; } = messageId;

    public MessageStatus Status { get; private set; } = MessageStatus.Unread;

    public void MarkAsRead()
    {
        Status = MessageStatus.Read;
    }
}