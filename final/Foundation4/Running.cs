using System;

public class Running : Activity
{
    private readonly double _distanceKm;

    public Running(DateTime date, int minutes, double distanceKm)
        : base(date, minutes)
    {
        if (distanceKm <= 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        _distanceKm = distanceKm;
    }

    public override double GetDistance() => _distanceKm;

    public override double GetSpeed() => SpeedFromDistance(GetDistance());

    public override double GetPace() => PaceFromDistance(GetDistance());
}