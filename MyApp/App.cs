namespace MyApp;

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

    public static int NetworkDelayTimes(int[][] times, int n, int k)
    {
        HashSet<int> reachableNodes = [k];
        Dictionary<int, HashSet<Tuple<int, int>>> graph = [];
        foreach (int[] time in times)
        {
            int origin = time[0];
            int target = time[1];
            reachableNodes.Add(time[1]);
            int dist = time[2];
            if (!graph.ContainsKey(origin))
            {
                graph.Add(origin, [new(target, dist)]);
            }
            else
            {
                graph[origin].Add(new(target, dist));
            }
        }
        if (reachableNodes.Count < n)
        {
            return -1;
        }

        HashSet<int> unvisitedNodes = [];
        for (int i = 1; i <= n; i++)
        {
            unvisitedNodes.Add(i);
        }

        unvisitedNodes.Remove(k);

        // if start not pointing at anything
        if (!graph.ContainsKey(k))
        {
            return -1;
        }

        HashSet<Tuple<int, int>> currentOrigins = [];
        foreach (Tuple<int, int> tuple in graph[k])
        {
            currentOrigins.Add(new(tuple.Item1, tuple.Item2));
        }

        int minPath = 0;

        // prevent inifinite loop between two nodes
        while (unvisitedNodes.Count > 0 && currentOrigins.Count > 0)
        {
            // do an iteration, move time in increments of 1
            minPath += 1;
            HashSet<Tuple<int, int>> newOrigins = [];

            foreach (Tuple<int, int> origin in currentOrigins)
            {
                // reached destination
                if (origin.Item2 - 1 == 0)
                {
                    if (unvisitedNodes.Contains(origin.Item1))
                    {
                        unvisitedNodes.Remove(origin.Item1);
                    }
                    if (graph.ContainsKey(origin.Item1))
                    {
                        foreach (Tuple<int, int> tuple in graph[origin.Item1])
                        {
                            newOrigins.Add(tuple);
                        }
                    }
                }
                else
                // continue traversing, reduce travel dist
                {
                    newOrigins.Add(new(origin.Item1, origin.Item2 - 1));
                }
            }
            currentOrigins = [.. newOrigins];
        }

        if (unvisitedNodes.Count == 0)
        {
            return minPath;
        }
        else
        {
            return -1;
        }
    }
}
