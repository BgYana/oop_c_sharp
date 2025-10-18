using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class RecipientArchiver(IArchiver archiver) : IRecipient
{
    public void ReceiveMessage(Message message)
    {
        archiver.ArchiveMessage(message);
    }
}