public class OutdoorGathering : Event
{
    private string _weatherForecast;

    public OutdoorGathering(string title, string description, string date, string time,
        Address address, string weatherForecast)
        : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public override string GetFullDetails()
    {
        return $"{GetStandardDetails()} \n Type: Outdoor Gathering \n Weather: {_weatherForecast}";

    }

    public override string GetShortDescription()
    {
        return $"OutdoorGathering: {GetTitle()} \n Date: {GetDate()}";
    }
}