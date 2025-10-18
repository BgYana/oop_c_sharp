namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationSystem;

public class TextNotification(string text) : INotificationSystem
{
    public void Notify()
    {
        Console.WriteLine(text);
    }
}