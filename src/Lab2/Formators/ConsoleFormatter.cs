using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public class ConsoleFormatter : IFormatter
{
    public void WriteHeader(Header header)
    {
        Console.WriteLine($"# {header.Title}");
    }

    public void WriteBody(Body body)
    {
        Console.WriteLine($"{body.Text}");
    }
}