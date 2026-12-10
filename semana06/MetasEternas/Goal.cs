using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;
    private bool _isComplete;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
        _isComplete = false;
    }

    public string ShortName => _shortName;
    public string Description => _description;
    public int Points => _points;
    public bool IsComplete => _isComplete;

    protected void MarkComplete()
    {
        _isComplete = true;
    }

    public abstract int RecordEvent();
    public abstract string GetDetailsString();
    public abstract string GetStringRepresentation();
}
