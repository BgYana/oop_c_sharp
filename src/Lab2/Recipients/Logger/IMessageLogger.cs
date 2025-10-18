using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients.Logger;

public interface IMessageLogger
{
    void Log(Message message);
}