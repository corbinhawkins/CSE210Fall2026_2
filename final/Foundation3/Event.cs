public abstract class Event
{
    private readonly string _title;
    private readonly string _description;
    private readonly string _date;
    private readonly string _time;
    private readonly Address _address;

    protected Event(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    protected abstract string EventType { get; }
    protected abstract string GetSpecificDetails();

    public string GetStandardDetails()
    {
        return $"{_title}\n{_description}\nDate: {_date}\nTime: {_time}\n" +
               $"Address: {_address.GetFormattedAddress()}";
    }

    public string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nType: {EventType}\n{GetSpecificDetails()}";
    }

    public string GetShortDescription()
    {
        return $"{EventType} - {_title} - {_date}";
    }
}