namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract class PassingResultBase
{
    public bool Result { get; }

    public string Comment { get; }

    public double Time { get; }

    protected PassingResultBase(
        bool result,
        double time,
        string comment)
    {
        Result = result;
        Time = time;
        Comment = comment;
    }
}