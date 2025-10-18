using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public class Topic(string name, ICollection<IRecipient> recipients)
{
    public Topic(string name) : this(name, []) { }

    public string Name { get; } = name;

    public void SendMessage(Message message)
    {
        foreach (IRecipient recipient in recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }

    public void AddRecipient(IRecipient recipient)
    {
        if (recipients.Contains(recipient))
            throw new EditingTopicException($"Recipient is already added to topic '{Name}'");

        recipients.Add(recipient);
    }

    public void RemoveRecipient(IRecipient recipient)
    {
        if (!recipients.Contains(recipient))
            throw new EditingTopicException($"Recipient '{recipient}' not found in topic '{Name}'");

        recipients.Remove(recipient);
    }

    public int RecipientsCount => recipients.Count;
}