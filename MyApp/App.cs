namespace MyApp;

/*
*   Design and implement a program that accepts lap times for Formula 1 race drivers. 
Return the "Last Lap Hero" - the driver who had the biggest improvement 
on their last lap compared to their average lap time.
*/

/*
int lap = 2;
Driver1: [],
Driver2: [],

Driver1: int,
Driver2: int,
*/

public class App
{
    static void Main(string[] args)
    {
        int result = AddNumbers(5, 12);
        Console.WriteLine(result);
    }

    static public int AddNumbers(int a, int b)
    {
        return a + b;
    }

    public static Dictionary<string, List<float>> DriverTimes = [];
    public static PriorityQueue<Tuple<string, float>, float> DriverLastImprovement = new();

    public static void RecordLap(string driver, float time)
    {
        if (!DriverTimes.ContainsKey(driver))
        {
            DriverTimes.Add(driver, new List<float> { time });
        }
        else
        {
            DriverTimes[driver].Add(time);
        }
        float avgTimes = DriverTimes[driver].ToArray().Average();
        float improvement = avgTimes - time;
        DriverLastImprovement.Enqueue(new(driver, time), improvement);
    }

    public static Tuple<string, float> CalculateLastLapHero()
    {
        return DriverLastImprovement.Dequeue();
    }
}
