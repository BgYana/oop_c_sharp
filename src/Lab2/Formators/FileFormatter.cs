using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public class FileFormatter : IFormatter
{
    private readonly string _filePath;

    public FileFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public void WriteHeader(Header header)
    {
        using var writer = new StreamWriter(_filePath);
        writer.WriteLine($"# {header.Title}");
    }

    public void WriteBody(Body body)
    {
        using var writer = new StreamWriter(_filePath);
        writer.WriteLine($"{body.Text}");
    }
}