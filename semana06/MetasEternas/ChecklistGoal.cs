public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string shortName, string description, int points, int target, int bonus)
        : base(shortName, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = 0;
    }

    public ChecklistGoal(string shortName, string description, int points,
        int target, int bonus, int amountCompleted)
        : base(shortName, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;

        if (_amountCompleted >= _target)
        {
            _amountCompleted = _target;
            MarkComplete();
        }
    }

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        _amountCompleted++;

        int earnedPoints = Points;
        if (_amountCompleted >= _target)
        {
            MarkComplete();
            earnedPoints += _bonus;
        }

        return earnedPoints;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete ? "[X]" : "[ ]";
        return $"{checkbox} {ShortName} ({Description}) -- Concluida {_amountCompleted}/{_target} vezes";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{ShortName}:{Description}:{Points}:{_bonus}:{_target}:{_amountCompleted}";
    }
}
