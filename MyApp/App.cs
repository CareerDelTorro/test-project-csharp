/*
*Given an array of intervals where intervals[i] = [starti, endi],
 merge all overlapping intervals, and return an array of the non-overlapping 
 intervals that cover all the intervals in the input.

 
Example 1:

Input: intervals = [[1,3],[2,6],[8,10],[15,18]]
Output: [[1,6],[8,10],[15,18]]
Explanation: Since intervals [1,3] and [2,6] overlap, merge them into [1,6].
Example 2:

Input: intervals = [[1,4],[4,5]]
Output: [[1,5]]
Explanation: Intervals [1,4] and [4,5] are considered overlapping.
Example 3:

Input: intervals = [[4,7],[1,4]]
Output: [[1,7]]
Explanation: Intervals [1,4] and [4,7] are considered overlapping.
 

Constraints:

1 <= intervals.length <= 104
intervals[i].length == 2
0 <= starti <= endi <= 104
*/

using System.Diagnostics;
using System.Numerics;

namespace MyApp;

public class App
{
    static void Main(string[] args)
    {
        int[][] input =
        [
            [4, 7],
            [1, 4]
        ];
        List<int[]> result = MergeIntervals(input).ToList();
        result.ForEach(arr => { Console.WriteLine($"[{arr[0]}, {arr[1]}]"); });
    }

    static public int[][] MergeIntervals(int[][] intervals)
    {
        List<int[]> sortedIntervals = [.. intervals];
        sortedIntervals.Sort((a, b) => a[0].CompareTo(b[0]));

        Queue<int[]> intervalsQueue = new(sortedIntervals);

        int[] mergedInterval = [-1, -1];
        List<int[]> intervalResult = [];

        while (intervalsQueue.Count > 0)
        {
            int[] interval = intervalsQueue.Dequeue();

            int newBeginIndex = interval[0];
            int newEndIndex = interval[1];

            int beginIndex = mergedInterval[0];
            int endIndex = mergedInterval[1];

            // no overlap
            if (newBeginIndex > endIndex)
            {
                // finish the interval, start a new one
                mergedInterval = [newBeginIndex, newEndIndex];
                intervalResult.Add(mergedInterval);
            }
            // overlap
            else
            {
                if (newEndIndex > endIndex)
                {
                    mergedInterval[1] = newEndIndex;
                }
            }
        }

        return [.. intervalResult];
    }
}
