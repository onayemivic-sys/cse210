using System.Text.Json.Serialization;

public class SimpleGoal : Goal
{
    [JsonInclude]
    public bool Completed {get; private set;}

    //required for Json deserialization.

    public SimpleGoal() : base()
    {
        
    }
    public SimpleGoal(string name, string reason, int points): base (name,reason, points)
    {
        Completed = false;
    }

    //a simple goal is completed when Completed is true.

    public override bool IsComplete
    {
        get { return Completed;}
    }

    //record the goal only once.
    public override int RecordEvent()
    {
        if (Completed)
        {
            return 0;
        }
         Completed = true;

         return Points;
    }

    //display the goal's progress.
    public override string GetProgress()
    {
        if (Completed)
        {
            return "[X]" + Name;
        }
         return"[ ]" + Name;
    }
} 