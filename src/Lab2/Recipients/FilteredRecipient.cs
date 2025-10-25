using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class FilteredRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportance _minPriority;

    public FilteredRecipient(IRecipient recipient, MessageImportance minPriority)
    {
        _recipient = recipient;
        _minPriority = minPriority;
    }

    public void ReceiveMessage(Message message)
    {
        if (message.Importance >= _minPriority)
        {
            _recipient.ReceiveMessage(message);
        }
    }
}