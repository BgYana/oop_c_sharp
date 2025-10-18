using Itmo.ObjectOrientedProgramming.Lab2.Archivers.Buffers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver(IBuffer buffer) : IArchiver
{
    public void ArchiveMessage(Message message)
    {
        buffer.SaveMessage(message);
    }
}