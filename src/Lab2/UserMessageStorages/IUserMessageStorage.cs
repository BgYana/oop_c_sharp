using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserMessageStorages;

public interface IUserMessageStorage
{
    void AddMessage(Message message);

    IReadOnlyList<UserMessage> ShowMessages();
}