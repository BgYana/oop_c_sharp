namespace Itmo.ObjectOrientedProgramming.Lab1;

public class ResultOfSimulation
{
    public bool Result { get; }

    public double Time { get; }

    public double Distance { get; }

    public string Comment { get; }

    public ResultOfSimulation(
        bool result,
        double time,
        double distance,
        string comment)
    {
        Result = result;
        Time = time;
        Distance = distance;
        Comment = comment;
    }

    public override string ToString()
    {
        string status = Result ? "Успешно" : "Неудача";
        return $"Результат симуляции: {status} " +
               $"{Comment}" +
               $"Время: {Time:F2} сек.\n" +
               $"Дистанция: {Distance:F2} м.\n" +
               $"{Comment}";
    }
}