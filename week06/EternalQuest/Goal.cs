using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;
    private bool _isComplete;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public bool IsComplete()
    {
        return _isComplete;
    }

    protected void SetComplete(bool value)
    {
        _isComplete = value;
    }

    public abstract int RecordEvent();
    public abstract string GetDetailsString();
    public abstract string GetStringRepresentation();
}
