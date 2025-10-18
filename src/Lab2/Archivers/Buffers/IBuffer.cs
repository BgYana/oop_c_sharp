using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers.Buffers;

public interface IBuffer
{
    void SaveMessage(Message message);
}