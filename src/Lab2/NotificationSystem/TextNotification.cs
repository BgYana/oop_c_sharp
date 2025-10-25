namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationSystem;

public class TextNotification : INotificationSystem
{
    private readonly string _text;

    public TextNotification(string text)
    {
        _text = text;
    }

    public void Notify()
    {
        Console.WriteLine(_text);
    }
}