using System;

public class NegativeGoal : Goal
{
    private int _timesTriggered;

    public NegativeGoal(string name, string description, int penaltyPoints)
        : base(name, description, penaltyPoints)
    {
        _timesTriggered = 0;
    }

    public NegativeGoal(string name, string description, int penaltyPoints, int timesTriggered)
        : base(name, description, penaltyPoints)
    {
        _timesTriggered = timesTriggered;
    }

    public override int RecordEvent()
    {
        _timesTriggered++;
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Penalty: -{GetPoints()} pts | Logged: {_timesTriggered} times";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_timesTriggered}";
    }
}