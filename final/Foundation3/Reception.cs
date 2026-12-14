public class Reception : Event
{
    private readonly string _rsvpEmail;

    public Reception(string title, string description, string date, string time,
        Address address, string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    protected override string EventType => "Reception";

    protected override string GetSpecificDetails()
    {
        return $"RSVP by email: {_rsvpEmail}";
    }
}