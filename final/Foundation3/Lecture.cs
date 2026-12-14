public class Lecture : Event
{
    private readonly string _speaker;
    private readonly int _capacity;

    public Lecture(string title, string description, string date, string time,
        Address address, string speaker, int capacity)
        : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    protected override string EventType => "Lecture";

    protected override string GetSpecificDetails()
    {
        return $"Speaker: {_speaker}\nCapacity: {_capacity} attendees";
    }
}