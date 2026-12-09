using System;

public class Swimming : Activity
{
    private int _laps;

    // Constructor
    public Swimming(DateTime date, int minutes, int laps)
        : base(date, minutes)
    {
        if (laps <= 0)
        {
            throw new ArgumentException("Laps must be greater than zero.");
        }

        _laps = laps;
    }

    // Calculates distance using the number of laps.
    public override double GetDistance()
    {
        return _laps * 50 / 1000.0 * 0.62;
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
        return "Swimming";
    }
}