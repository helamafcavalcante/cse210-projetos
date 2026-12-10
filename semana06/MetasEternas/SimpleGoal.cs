public class SimpleGoal : Goal
{
    public SimpleGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
    }

    public SimpleGoal(string shortName, string description, int points, bool isComplete)
        : base(shortName, description, points)
    {
        if (isComplete)
        {
            MarkComplete();
        }
    }

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        MarkComplete();
        return Points;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete ? "[X]" : "[ ]";
        return $"{checkbox} {ShortName} ({Description})";
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{ShortName}:{Description}:{Points}:{IsComplete}";
    }
}
