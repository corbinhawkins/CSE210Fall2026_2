using System;

public abstract class Activity
{
    private readonly DateTime _date;
    private readonly int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        if (minutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(minutes));

        _date = date;
        _minutes = minutes;
    }

    protected int Minutes => _minutes;

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    protected double SpeedFromDistance(double kilometers)
    {
        return kilometers / _minutes * 60.0;
    }

    protected double PaceFromDistance(double kilometers)
    {
        return _minutes / kilometers;
    }

    public string GetSummary()
    {
        string activityName = GetType().Name;
        return $"{_date:dd MMM yyyy} {activityName} ({_minutes} min): " +
               $"Distance: {GetDistance():0.0#} km, Speed: {GetSpeed():0.0#} kph, " +
               $"Pace: {GetPace():0.0#} min per km";
    }
}