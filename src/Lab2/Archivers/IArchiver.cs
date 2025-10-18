using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public interface IArchiver
{
    void ArchiveMessage(Message message);
}