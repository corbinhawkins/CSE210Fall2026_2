using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        List<Activity> activities = new List<Activity>
        {
            new Running(new DateTime(2026, 11, 3), 30, 4.8),
            new Cycling(new DateTime(2026, 11, 4), 45, 24.0),
            new Swimming(new DateTime(2026, 11, 5), 20, 16)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}