using System.Text.Json.Serialization;

public class ChecklistGoal : Goal
{
    [JsonInclude]
    public int TimesCompleted {get; private set; }
    [JsonInclude]
    public int TargetCount {get; private set; }

    [JsonInclude]
    public int BonusPoints {get; private set; }

    public ChecklistGoal(): base()
    {
        
    }
    public ChecklistGoal(string name,string reason, int points, int targetCount, int bonusPoints) : base(name, reason, points)
    {
        TimesCompleted = 0;
        TargetCount = targetCount;
        BonusPoints = bonusPoints;
    }
    // the goal is complete when the target is reached.
    public override bool IsComplete
    {
        get {return TimesCompleted >= TargetCount;}
    }
    public override int RecordEvent()
    {
     //prevent progress beyond the target.
     if (IsComplete)
        {
            return 0;
        }

        TimesCompleted++;
        int earnedPoints = Points;

        //give the bonus when the target is reached.
        if (TimesCompleted == TargetCount)
        {
            earnedPoints += BonusPoints;
        }
        return earnedPoints;
    }
    public override string GetProgress()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return status + Name + "--Completed" + TimesCompleted + "/" + TargetCount + "times";
    }
}