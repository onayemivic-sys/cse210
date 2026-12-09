using System;
using System.Globalization;

public abstract class Activity
{
    //private member variables shared be all activities.
    private DateTime _date;
    private int _minutes;

    //constructor
    public Activity(DateTime date, int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentException("Duration must be greater than zero.");
        }
        _date = date;
        _minutes = minutes;
    }

    //method to access shared information.

    public DateTime GetDate()
    {
        return _date;
    }
    public int GetMinutes()
    {
        return _minutes;
    }

    //Abstract methods: these must be implemented by the child class.
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    //each child class provided its own activity name.
    protected abstract string GetActivityName();

    //produces a summary of the activity.
    public string GetSummary()
    {
        return $"{_date.ToString("dd mm YYYY",CultureInfo.InvariantCulture)}" + $"{GetActivityName()} ({_minutes} min) - " + $"Distance: {GetDistance():0.0} miles, " + $"Speed: {GetSpeed(): 0.0} mph," +
        $"Pace: {GetPace():0.0} min per mile";
    }
}