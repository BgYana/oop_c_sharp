using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public class Topic
{
    public string Name { get; }

    private readonly ICollection<IRecipient> _recipients;

    public Topic(string name) : this(name, []) { }

    public Topic(string name, ICollection<IRecipient> recipients)
    {
        Name = name;
        _recipients = recipients;
    }

    public void SendMessage(Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.ReceiveMessage(message);
        }
    }
}