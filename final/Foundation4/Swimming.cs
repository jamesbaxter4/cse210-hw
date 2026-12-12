public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int minutes, int laps)
    : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000 * 0.62;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetMinutes();
    }

    public override string GetSummary()
    {
        return $"{GetDate()} Activity ({GetMinutes()} min): " +
        $"Distance: {GetDistance():F2} miles, " +
        $"Speed: {GetSpeed():F2} mph, " +
        $"Pace: {GetPace():F2} min per mile";
    }
}