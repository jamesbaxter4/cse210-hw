public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus)
        : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    // This constructor is used when restoring a saved goal.
    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;

        if (_amountCompleted < 0)
        {
            _amountCompleted = 0;
        }

        if (_amountCompleted > _target)
        {
            _amountCompleted = _target;
        }
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;
        int pointsEarned = GetPoints();

        if (IsComplete())
        {
            pointsEarned += _bonus;
        }

        return pointsEarned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {GetShortName()} ({GetDescription()}) -- Completed {_amountCompleted}/{_target} times";
    }

// ENCODING
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{Goal.Encode(GetShortName())}|{Goal.Encode(GetDescription())}|{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }
}