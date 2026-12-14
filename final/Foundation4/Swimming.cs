using System;

public class Swimming : Activity
{
    private const double MetersPerLap = 50.0;
    private readonly int _laps;

    public Swimming(DateTime date, int minutes, int laps)
        : base(date, minutes)
    {
        if (laps <= 0)
            throw new ArgumentOutOfRangeException(nameof(laps));

        _laps = laps;
    }

    public override double GetDistance() => _laps * MetersPerLap / 1000.0;

    public override double GetSpeed() => SpeedFromDistance(GetDistance());

    public override double GetPace() => PaceFromDistance(GetDistance());
}