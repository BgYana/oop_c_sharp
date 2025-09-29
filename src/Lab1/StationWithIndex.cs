namespace Itmo.ObjectOrientedProgramming.Lab1;

public class StationWithIndex
{
    public int Index { get; }

    public Station Station { get; }

    public StationWithIndex(Station station, int index)
    {
        Station = station;
        Index = index;
    }
}