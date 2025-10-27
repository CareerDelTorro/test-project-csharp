using System.Globalization;

namespace MyApp;

public class App
{
    static void Main(string[] args)
    {
        int result = AddNumbers(5, 12);
        Console.WriteLine(result);

        MyCalendar cal = new();
        // [47,50],[33,41],[39,45],[33,42],[25,32]
        Console.Write(cal.Book(47, 50));
        Console.Write(cal.Book(33, 41));
        Console.Write(cal.Book(39, 45));
        Console.Write(cal.Book(33, 42));
        Console.Write(cal.Book(25, 32));


    }

    static public int AddNumbers(int a, int b)
    {
        return a + b;
    }

}

public class MyCalendar
{

    private static List<Meeting> meetings = [];

    public MyCalendar()
    {
        // represent the start of the timeline
        meetings.Add(new Meeting
        {
            MeetingStart = 0,
            MeetingEnd = 0,
        });
    }

    public bool Book(int startTime, int endTime)
    {
        // find the closest ending time of a previous meeting
        Meeting? previousMeeting = meetings
            .Where(m => m.MeetingEnd <= startTime)
            .OrderByDescending(m => m.MeetingEnd)
            .FirstOrDefault();

        if (previousMeeting == null)
        {
            return false;
        }

        // perform times check
        if (previousMeeting.MeetingEnd <= startTime
        && (previousMeeting.Next == null || previousMeeting.Next.MeetingStart >= endTime))
        {
            Meeting newMeeting = new Meeting
            {
                MeetingStart = startTime,
                MeetingEnd = endTime,
                Prev = previousMeeting,
                Next = previousMeeting.Next
            };

            if (previousMeeting.Next != null)
            {
                previousMeeting.Next.Prev = newMeeting;
            }
            previousMeeting.Next = newMeeting;
            meetings.Add(newMeeting);
            return true;
        }
        else
        {
            return false;
        }
    }

    private class Meeting
    {
        public int MeetingStart;
        public int MeetingEnd;
        public Meeting? Prev;
        public Meeting? Next;
    }
}

