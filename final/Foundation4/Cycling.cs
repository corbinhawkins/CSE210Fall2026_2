using System;

public class Cycling : Activity
{
    private readonly double _speedKph;

    public Cycling(DateTime date, int minutes, double speedKph)
        : base(date, minutes)
    {
        if (speedKph <= 0)
            throw new ArgumentOutOfRangeException(nameof(speedKph));

        _speedKph = speedKph;
    }

    public override double GetDistance() => _speedKph * Minutes / 60.0;

    public override double GetSpeed() => _speedKph;

    public override double GetPace() => 60.0 / _speedKph;
}