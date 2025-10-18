using Itmo.ObjectOrientedProgramming.Lab2.Formators;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormattingArchiver(IFormatter formatter) : IArchiver
{
    public void ArchiveMessage(Message message)
    {
        formatter.WriteHeader(message.Header);
        formatter.WriteBody(message.Body);
    }
}