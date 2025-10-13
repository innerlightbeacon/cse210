using System;

class Program
{
    
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running run = new Running("03 Nov 2025", 30, 4.8);
        Cycling bike = new Cycling("04 Nov 2025", 45, 20);
        Swimming swim = new Swimming("05 Nov 2025", 25, 30);

        activities.Add(run);
        activities.Add(bike);
        activities.Add(swim);

        foreach (Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }
    }
}
