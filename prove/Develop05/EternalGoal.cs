using System.Diagnostics.Contracts;

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
    : base(name,description,points)
    {

    }

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"{GetShortName()} ({GetDescription()})";
    }

// ENCODING
    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Goal.Encode(GetShortName())}|{Goal.Encode(GetDescription())}|{GetPoints()}";

    }
}