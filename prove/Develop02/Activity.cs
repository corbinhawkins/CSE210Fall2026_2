using System;
using System.Diagnostics;
using System.Threading;

abstract class Activity
{
    private static readonly TimeSpan MessagePause = TimeSpan.FromSeconds(3);
    private const string SpinnerFrames = "|/-\\";

    private readonly string _name;
    private readonly string _description;
    private readonly Stopwatch _sessionTimer = new Stopwatch();
    private int _durationSeconds;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected TimeSpan TimeRemaining =>
        TimeSpan.FromSeconds(_durationSeconds) - _sessionTimer.Elapsed;

    public void Run()
    {
        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        if (!ReadDuration())
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(MessagePause);
        Console.WriteLine();

        if (!PrepareActivity())
        {
            Console.WriteLine();
            return;
        }

        _sessionTimer.Restart();
        RunActivity();
        _sessionTimer.Stop();
        DisplayEndingMessage();
    }

    protected virtual bool PrepareActivity()
    {
        return true;
    }

    protected abstract void RunActivity();

    protected TimeSpan LimitToRemainingTime(TimeSpan limit)
    {
        TimeSpan remaining = TimeRemaining;
        return remaining < limit ? remaining : limit;
    }

    protected static void ShowCountdown(TimeSpan duration)
    {
        Stopwatch countdown = Stopwatch.StartNew();
        int seconds = (int)Math.Ceiling(duration.TotalSeconds);

        while (seconds > 0)
        {
            Console.Write($"{seconds} ");
            TimeSpan nextTick = duration - TimeSpan.FromSeconds(seconds - 1);
            Pause(nextTick - countdown.Elapsed);
            seconds--;
        }

        Console.WriteLine();
    }

    protected static void ShowSpinner(TimeSpan duration)
    {
        TimeSpan frameLength = TimeSpan.FromMilliseconds(250);
        bool redirected = Console.IsOutputRedirected;
        Stopwatch spinner = Stopwatch.StartNew();

        for (int frame = 0; spinner.Elapsed < duration; frame++)
        {
            Console.Write(redirected ? '.' : SpinnerFrames[frame % SpinnerFrames.Length]);
            TimeSpan remaining = duration - spinner.Elapsed;
            Pause(remaining < frameLength ? remaining : frameLength);

            if (!redirected)
            {
                Console.Write('\b');
            }
        }

        if (!redirected)
        {
            Console.Write(" \b");
        }
    }

    protected static void Pause(TimeSpan duration)
    {
        if (duration > TimeSpan.Zero)
        {
            Thread.Sleep((int)Math.Ceiling(duration.TotalMilliseconds));
        }
    }

    private bool ReadDuration()
    {
        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine();

            if (input == null)
            {
                return false;
            }

            if (int.TryParse(input, out int seconds) && seconds > 0)
            {
                _durationSeconds = seconds;
                return true;
            }

            Console.WriteLine("Please enter a positive whole number of seconds.");
        }
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(MessagePause);
        Console.WriteLine();

        string unit = _durationSeconds == 1 ? "second" : "seconds";
        Console.WriteLine($"You have completed {_durationSeconds} {unit} of the {_name} Activity.");
        ShowSpinner(MessagePause);
        Console.WriteLine();
        Console.WriteLine();
    }
}