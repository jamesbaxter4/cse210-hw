public class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, int minutes, double speed)
    : base(date, minutes)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return _speed * GetMinutes() / 60;
    }

    public override double GetSpeed()
    {
        return _speed;

    }

    public override double GetPace()
    {
        return 60 / GetSpeed();
    }

    public override string GetSummary()
    {
        return $"{GetDate()} Activity ({GetMinutes()} min): " +
        $"Distance: {GetDistance():F2} miles, " +
        $"Speed: {GetSpeed():F2} mph, " +
        $"Pace: {GetPace():F2} min per mile";
    }
}