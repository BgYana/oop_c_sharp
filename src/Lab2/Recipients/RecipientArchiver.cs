using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class RecipientArchiver : IRecipient
{
    private readonly IArchiver _archiver;

    public RecipientArchiver(IArchiver archiver)
    {
        _archiver = archiver;
    }

    public void ReceiveMessage(Message message)
    {
        _archiver.ArchiveMessage(message);
    }
}