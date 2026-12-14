public class OutdoorGathering : Event
{
    private readonly string _weatherForecast;

    public OutdoorGathering(string title, string description, string date, string time,
        Address address, string weatherForecast)
        : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    protected override string EventType => "Outdoor Gathering";

    protected override string GetSpecificDetails()
    {
        return $"Weather forecast: {_weatherForecast}";
    }
}