using System;

public class SimpleGoal : Goal
{
    private bool _completed;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _completed = false;
    }

    public override int RecordEvent()
    {
        if (!_completed)
        {
            _completed = true;
            SetComplete(true);
            return GetPoints();
        }
        else
        {
            return 0;
        }
    }

    private int GetPoints()
    {
        return int.Parse(GetStringRepresentation().Split('|')[3]);
    }

    public override string GetDetailsString()
    {
        string box = _completed ? "[X]" : "[ ]";
        return $"{box} {GetShortName()}";
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{GetShortName()}|{_completed}";
    }
}
