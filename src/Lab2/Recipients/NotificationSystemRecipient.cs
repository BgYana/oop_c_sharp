using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystem;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class NotificationSystemRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly INotificationSystem _notificationSystem;
    private readonly IReadOnlyCollection<string> _suspiciousWords;

    public NotificationSystemRecipient(
        IRecipient recipient,
        INotificationSystem notificationSystem,
        IReadOnlyCollection<string> suspiciousWords)
    {
        _recipient = recipient;
        _notificationSystem = notificationSystem;
        _suspiciousWords = suspiciousWords;
    }

    public void ReceiveMessage(Message message)
    {
        if (ContainsSuspiciousWords(message))
        {
            _notificationSystem.Notify();
        }

        _recipient.ReceiveMessage(message);
    }

    private bool ContainsSuspiciousWords(Message message)
    {
        string textToCheck = $"{message.Header} {message.Body}";

        return _suspiciousWords.Any(word => textToCheck.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}