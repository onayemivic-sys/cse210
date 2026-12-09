using System.Text.Json.Serialization;
// this is the parent class for all goal types.
// the attributes tell JSON to save and restore derived goal objects.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "goalType")]
[JsonDerivedType(typeof(SimpleGoal),"simple")]
[JsonDerivedType(typeof(EternalGoal),"eternal")]
[JsonDerivedType(typeof(ChecklistGoal),"checklist")]

public abstract class Goal
{
    //Shared info for every goal.
    [JsonInclude]
    public string Name {get; private set;} ="";

    [JsonInclude]
    public string Reason {get; private set;} ="";

    [JsonInclude]
    public int Points {get; private set;} 

    //Every goal must defined by its own completion status.
    [JsonIgnore]
    public abstract bool IsComplete {get;}

    //constructor.
    protected Goal(string name, string reason, int points)
    {
        Name = name;
        Reason = reason;
        Points = points;
    }

    //Required for JSON deserialization.
    protected Goal()
    {
        
    }
    //Every derived class must implement these methods.
    public abstract int RecordEvent();

    public abstract string GetProgress();
}