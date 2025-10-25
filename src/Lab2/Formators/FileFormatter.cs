namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public class FileFormatter : IFormatter
{
    private readonly string _filePath;

    public FileFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public void WriteTitle(string title)
    {
        using var writer = new StreamWriter(_filePath);
        writer.WriteLine(title);
    }

    public void WriteBody(string body)
    {
        using var writer = new StreamWriter(_filePath);
        writer.WriteLine(body);
    }
}