namespace Itmo.ObjectOrientedProgramming.Lab2.Formators;

public class MarkDownFormatter : IFormatter
{
    private readonly IFormatter _formatter;

    public MarkDownFormatter(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void WriteTitle(string title)
    {
        _formatter.WriteTitle($"#{title}");
    }

    public void WriteBody(string body)
    {
        _formatter.WriteBody($"{body}");
    }
}