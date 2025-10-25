namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public class ConsoleFormatter : IFormatter
{
    public void WriteTitle(string title)
    {
        Console.WriteLine(title);
    }

    public void WriteBody(string body)
    {
        Console.WriteLine(body);
    }
}