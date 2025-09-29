using System.Diagnostics;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1;

internal static class Program
{
    private static void ReadInput(string inputSuggestion, Action<string> parse, string parseErrorFormat)
    {
        while (true)
        {
            Console.Write(inputSuggestion);
            string? input = Console.ReadLine()?.Trim();

            if (input is null)
            {
                continue;
            }

            try
            {
                parse(input);
                break;
            }
            catch (Exception)
            {
                Console.WriteLine(parseErrorFormat);
            }
        }
    }

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var route = new Route();
        Train? train = null;
        double deltaTime = 0;

        // Чтение характеристик поезда
        const string trainInputSuggestion =
            "Enter train mass in kilograms and maximum force in Newtons (separated by space): ";
        Action<string> parseTrainSetting = input =>
        {
            string[] parts = input.Split(' ');
            double weight = double.Parse(parts[0]);
            double maxForce = double.Parse(parts[1]);

            train = new Train(weight, maxForce);
        };
        const string trainParsingErrorFormat = "Error! Format: <mass> <max.force>";
        ReadInput(trainInputSuggestion, parseTrainSetting, trainParsingErrorFormat);

        // Чтение Delta Time
        const string deltaTimeInputSuggestion = "Enter deltaTime in <Double> format (recommended precision <= 1 sec.): ";
        Action<string> parseDeltaTimeSetting = input =>
        {
            deltaTime = double.Parse(input);
        };
        const string deltaTimeParsingErrorFormat = "Error! Please enter a valid number.";
        ReadInput(deltaTimeInputSuggestion, parseDeltaTimeSetting, deltaTimeParsingErrorFormat);

        // Чтение элементов маршрута
        Console.WriteLine("Enter route elements (Segment: <length> <force> or Station: <velocity> <time>, END to finish input):");
        bool readEnd = false;
        Action<string> parseOneRouteLine = input =>
        {
            if (input?.ToLower(System.Globalization.CultureInfo.CurrentCulture) == "end")
            {
                readEnd = true;
                return;
            }

            ArgumentNullException.ThrowIfNull(input);

            if (input.StartsWith("segment:", StringComparison.CurrentCultureIgnoreCase))
            {
                try
                {
                    string[] parts = input.Split(' ');
                    double length = double.Parse(parts[1]);
                    double force = double.Parse(parts[2]);

                    route.AddSegment(new RouteSegment(length, force));
                }
                catch
                {
                    Console.WriteLine("Error! Format: Segment: <length> <force>");
                }
            }
            else if (input.StartsWith("station:", StringComparison.CurrentCultureIgnoreCase))
            {
                try
                {
                    string[] parts = input.Split(' ');
                    double velocity = double.Parse(parts[1]);
                    double time = double.Parse(parts[2]);

                    route.AddStation(new Station(velocity, time));
                }
                catch
                {
                    Console.WriteLine("Error! Format: Station: <velocity> <time>");
                }
            }
            else
            {
                Console.WriteLine("Unknown command. Use Segment:, Station: or END");
            }
        };
        while (!readEnd)
        {
            ReadInput(string.Empty, parseOneRouteLine, string.Empty);
        }

        // Чтение максимальной скорости остановки
        const string maxTrainvelocityInputSuggestion =
            "Enter maximum velocity at the end of the route in <Double> format: ";
        Action<string> parseMaxTrainvelocity = input =>
        {
            double maxvelocity = double.Parse(input);
            route.SetMaxVelocityAtTheEnd(maxvelocity);
        };
        const string maxTrainvelocityParsingErrorFormat = "Error! Please enter a valid number.";
        ReadInput(maxTrainvelocityInputSuggestion, parseMaxTrainvelocity, maxTrainvelocityParsingErrorFormat);

        Debug.Assert(train is not null, nameof(train) + " != null");
        var sim = new Simulation(train, route, deltaTime);
        Console.WriteLine("ОК");
        ResultOfSimulation result = sim.RunSimulation();
        Console.WriteLine(result);
    }
}