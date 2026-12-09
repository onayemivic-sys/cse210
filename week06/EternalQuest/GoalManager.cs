using System.Text.Json;
using System.Text.Json.Serialization;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private string _lastReminderDate;

    private const string FILE_NAME = "eternal-quest.json";

    public int Score
    {
        get {return _score;}
    }
    public int Level
    {
        get {return (_score / 500) + 1;}
    }

    public IReadOnlyList<Goal> Goals
    {
        get { return _goals.AsReadOnly();}
    }

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _lastReminderDate = "";
    }

    //add new goals.
    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }
    // record progress towards a goal.
    public int RecordGoal(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            return -1;
        } 
        int pointsEarned = _goals[index].RecordEvent();
        _score += pointsEarned;
        return pointsEarned;
    }

    //check whether today's reminder has already appeared.
    public bool ShouldShowReminder()
    {
        string today = DateTime.Today.ToString("yyyy-mm-dd");

        if (_lastReminderDate == today)
        {
            return false;
        }
        _lastReminderDate = today;
        return true;
    } 
    //save the goal and score to the JSON file.

    public void Save()
    {
        var data = new QuestData
        {
            Score = _score,
            Goals = _goals,
            LastReminderDate = _lastReminderDate
        };
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(FILE_NAME, json);
    }

    //load previously saved info.
    public static GoalManager Load()
    {
        if (!File.Exists(FILE_NAME))
        {
            return new GoalManager();
        }
        string json = File.ReadAllText(FILE_NAME);

        var data = JsonSerializer.Deserialize<QuestData>(json);
        if (data == null)
        {
            return new GoalManager();
        }
        GoalManager manager = new GoalManager();
        manager._score = data.Score;
        manager._goals = data.Goals ?? new List<Goal>();
        manager._lastReminderDate = data.LastReminderDate??"";

        return manager;
    }
    //this class hold the info that json saves.
    private class QuestData
    {
        public int Score {get; set; }

        public List<Goal> Goals {get;set; } = new List<Goal>();

        public string LastReminderDate {get;set;} = "";
    }
}