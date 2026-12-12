using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("Nov. 03, 2026", 30, 2.7);

        Cycling cycling = new Cycling("Nov. 23, 2026", 60, 20);

        Swimming swimming = new Swimming("Dec. 13, 2026", 10, 10);


        List<Activity> activities = new List<Activity>();

        
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);


        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}