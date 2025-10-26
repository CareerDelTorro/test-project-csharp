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

    public static int[] TopKFrequent(int[] nums, int k)
    {
        Dictionary<int, int> countPerNumber = [];

        Dictionary<int, HashSet<int>> numberPerCount = [];

        foreach (int num in nums)
        {
            if (!countPerNumber.ContainsKey(num))
            {
                countPerNumber.Add(num, 1);
                if (!numberPerCount.ContainsKey(1))
                {
                    numberPerCount.Add(1, new HashSet<int> { num });
                }
                else
                {
                    numberPerCount[countPerNumber[num]].Add(num);
                }
            }
            else
            {
                numberPerCount[countPerNumber[num]].Remove(num);
                if (numberPerCount[countPerNumber[num]].Count == 0)
                {
                    numberPerCount.Remove(countPerNumber[num]);
                }
                countPerNumber[num]++;
                if (!numberPerCount.ContainsKey(countPerNumber[num]))
                {
                    numberPerCount.Add(countPerNumber[num], new HashSet<int> { num });
                }
                else
                {
                    numberPerCount[countPerNumber[num]].Add(num);
                }
            }
        }

        List<int> result = [];
        for (int i = numberPerCount.Keys.Max(); k > 0 && i > 0; i--)
        {
            if (numberPerCount.ContainsKey(i))
            {
                if (numberPerCount[i].Count < k)
                {
                    result.AddRange(numberPerCount[i]);
                    k -= numberPerCount[i].Count;
                }
                else
                {
                    result.AddRange(numberPerCount[i].Take(k));
                    break;
                }
            }
        }

        return result.ToArray();
    }
}
