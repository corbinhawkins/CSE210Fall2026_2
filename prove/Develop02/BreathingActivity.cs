using System;

class BreathingActivity : Activity
{
    private static readonly TimeSpan InhaleLength = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan ExhaleLength = TimeSpan.FromSeconds(6);

    public BreathingActivity()
        : base(
            "Breathing",
            "This activity will help you relax by guiding you through slow breaths. " +
            "Clear your mind and focus on your breathing.")
    {
    }

    protected override void RunActivity()
    {
        bool breathingIn = true;

        while (TimeRemaining > TimeSpan.Zero)
        {
            Console.Write(breathingIn ? "Breathe in... " : "Breathe out... ");
            TimeSpan phaseLength = breathingIn ? InhaleLength : ExhaleLength;
            ShowCountdown(LimitToRemainingTime(phaseLength));
            breathingIn = !breathingIn;
        }
    }
}