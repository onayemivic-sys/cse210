using System;

public class Cycling : Activity
{
    private double _speed;

    // Constructor
    public Cycling(DateTime date, int minutes, double speed)
        : base(date, minutes)
    {
        if (speed <= 0)
        {
            throw new ArgumentException("Speed must be greater than zero.");
        }

        _speed = speed;
    }

    // Calculates distance using speed and time.
    public override double GetDistance()
    {
        return _speed * GetMinutes() / 60;
    }

    // Returns the recorded cycling speed.
    public override double GetSpeed()
    {
        return _speed;
    }

    // Calculates pace in minutes per mile.
    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }

    // Returns the activity name.
    protected override string GetActivityName()
    {
        return "Cycling";
    }
}