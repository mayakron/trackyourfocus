@@using System.IO
@@using System.Linq

static int Main(string[] args)
{
    Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

    var logFilePath = args[0];

    var activities = new List<Activity>();

    Activity activity = null;

    foreach (var line in File.ReadAllLines(logFilePath))
    {
        if (!string.IsNullOrEmpty(line))
        {
            var phaseTime = DateTime.Parse(line.Substring(0, 19));

            var phaseName = line.Substring(20, 3);

            var activityName = line.Substring(24);

            switch (phaseName)
            {
                case "STA":

                    activity = new Activity { StartTime = phaseTime, Name = activityName };

                    activities.Add(activity);

                    break;

                case "END":

                    if (activity.Name != activityName)
                    {
                        throw new Exception(string.Format("Activity END does not match activity STA in line: {0}", line));
                    }

                    activity.EndTime = phaseTime;

                    break;
            }
        }
    }

    foreach (var activityGroupByDay in (from a in activities group a by a.StartTime.Date into g select new { Group = g, SumDurationTotalHours = g.Sum(a => a.Duration.TotalHours) }).OrderBy(g => g.Group.Key))
    {
        Console.WriteLine();
        Console.WriteLine("{0}: {1:N4} hours", activityGroupByDay.Group.Key.ToString("yyyy-MM-dd"), activityGroupByDay.SumDurationTotalHours);
        Console.WriteLine();

        foreach (var activityGroupByName in (from a in activityGroupByDay.Group group a by a.Name into g select new { Group = g, SumDurationTotalHours = g.Sum(a => a.Duration.TotalHours) }).OrderByDescending(g => g.SumDurationTotalHours))
        {
            Console.WriteLine("{0}: {1:N4} hours", activityGroupByName.Group.Key, activityGroupByName.SumDurationTotalHours);
        }
    }

    return 0;
}

class Activity
{
    public TimeSpan Duration
    {
        get
        {
            return this.EndTime.Subtract(this.StartTime);
        }
    }

    public DateTime EndTime;

    public string Name;

    public DateTime StartTime;
}