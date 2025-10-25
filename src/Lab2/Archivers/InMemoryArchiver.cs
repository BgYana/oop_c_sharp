using Itmo.ObjectOrientedProgramming.Lab2.Archivers.Buffers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly IBuffer _buffer;

    public InMemoryArchiver(IBuffer buffer)
    {
        _buffer = buffer;
    }

    public void ArchiveMessage(Message message)
    {
        _buffer.SaveMessage(message);
    }
}