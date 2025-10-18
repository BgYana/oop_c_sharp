namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class RecipientGroup(ICollection<IRecipient> recipients) : IRecipient
{
    public RecipientGroup() : this([]) { }

    public void ReceiveMessage(Messages.Message message)
    {
        foreach (IRecipient recipient in recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }

    public void AddRecipient(IRecipient recipient)
    {
        recipients.Add(recipient);
    }

    public bool RemoveRecipient(IRecipient recipient)
    {
        return recipients.Remove(recipient);
    }

    public int RecipientsCount => recipients.Count;
}