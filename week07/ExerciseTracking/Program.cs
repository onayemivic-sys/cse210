using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list that can hold different Activity objects.
        List<Activity> activities = new List<Activity>();

        // Create one object for each exercise.
        Running running = new Running(
            new DateTime(2026, 12, 3), 30, 3.0);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 4), 30, 12.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 5), 30, 40);

        // Add all three objects to the same list.
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the exercise summaries.
        Console.WriteLine("EXERCISE TRACKING REPORT");
        Console.WriteLine("========================");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}