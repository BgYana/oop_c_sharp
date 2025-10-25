namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class RecipientGroup : IRecipient
{
    private readonly ICollection<IRecipient> _recipients;

    public RecipientGroup(ICollection<IRecipient> recipients)
    {
        _recipients = recipients;
    }

    public RecipientGroup() : this([]) { }

    public void ReceiveMessage(Messages.Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }

    public bool AddRecipient(IRecipient recipient)
    {
        if (_recipients.Contains(recipient) || recipient == this)
        {
            return false;
        }

        _recipients.Add(recipient);
        return true;
    }

    public bool RemoveRecipient(IRecipient recipient)
    {
        return _recipients.Remove(recipient);
    }

    public int RecipientsCount => _recipients.Count;
}