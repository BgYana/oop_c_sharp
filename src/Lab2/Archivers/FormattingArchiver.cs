using Itmo.ObjectOrientedProgramming.Lab2.Formators;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormattingArchiver : IArchiver
{
    private readonly IFormatter _formatter;

    public FormattingArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void ArchiveMessage(Message message)
    {
        _formatter.WriteTitle(message.Header.Title);
        _formatter.WriteBody(message.Body.Text);
    }
}