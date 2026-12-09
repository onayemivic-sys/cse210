using System.Text.Json.Serialization;

public class EternalGoal : Goal
{
    [JsonInclude]
    public int TimesCompleted {get; private set;}

    public EternalGoal() : base()
    {
        
    }

    public EternalGoal (string name, string reason, int points) : base (name, reason, points)
    {
        TimesCompleted = 0;
    }

    //Eternal goals are never permanently complete.

    public override bool IsComplete
    {
      get {return false;}   
    }
    //Every recorded event awards points.
    public override int RecordEvent()
    {
        TimesCompleted ++;
        return Points;
    }

    //display how many times the goal has been recorded.
    public override string GetProgress()
    {
        return "[ ]" + Name + "--Completed" + TimesCompleted + "times";
    }
}