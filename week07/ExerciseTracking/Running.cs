using System;

public class Running : Activity
{
    private double _distance;

    // Constructor
    public Running(DateTime date, int minutes, double distance)
        : base(date, minutes)
    {
        if (distance <= 0)
        {
            throw new ArgumentException("Distance must be greater than zero.");
        }

        _distance = distance;
    }

    // Returns the distance covered.
    public override double GetDistance()
    {
        return _distance;
    }

    // Calculates speed in miles per hour.
    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }

    // Calculates pace in minutes per mile.
    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }

    // Returns the activity name.
    protected override string GetActivityName()
    {
        return "Running";
    }
}