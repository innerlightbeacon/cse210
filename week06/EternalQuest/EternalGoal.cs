using System;

public class EternalGoal : Goal
{
    private int _points;

    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _points = points;
    }

    public override int RecordEvent()
    {
        return _points;
    }

    public override string GetDetailsString()
    {
        return $"[∞] {GetShortName()}";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{GetShortName()}|{_points}";
    }
}
