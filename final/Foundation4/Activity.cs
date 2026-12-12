public class Activity
{
    private string _date;
    private int _minutes;

    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public virtual double GetDistance()
    {
         return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;

    }

    public virtual double GetPace()
    {
        return 0;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    public string GetDate()
    {
        return _date;
    }

    public virtual string GetSummary()
    {
        return $"{_date} Activity ({_minutes} min): " +
        $"Distance: {GetDistance():F2} miles, " +
        $"Speed: {GetSpeed():F2} mph, " +
        $"Pace: {GetPace():F2} min per mile";

    }


}