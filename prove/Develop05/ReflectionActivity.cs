using System;

class ReflectionActivity : Activity
{
    private static readonly TimeSpan QuestionTime = TimeSpan.FromSeconds(5);

    private readonly PromptDeck _prompts = new PromptDeck(
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless.");

    private readonly PromptDeck _questions = new PromptDeck(
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different from other times when you were less successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?");

    public ReflectionActivity()
        : base(
            "Reflection",
            "This activity will help you reflect on times when you showed strength and resilience, " +
            "and consider how to use those strengths in other parts of your life.")
    {
    }

    protected override bool PrepareActivity()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine($"  --- {_prompts.Next()} ---");
        Console.WriteLine();
        Console.Write("When you have an experience in mind, press Enter to continue. ");

        if (Console.ReadLine() == null)
        {
            return false;
        }

        Console.WriteLine();
        Console.WriteLine("Reflect on each question as it appears.");
        Console.Write("You may begin in: ");
        ShowCountdown(TimeSpan.FromSeconds(3));
        Console.WriteLine();
        return true;
    }

    protected override void RunActivity()
    {
        while (TimeRemaining > TimeSpan.Zero)
        {
            Console.Write($"> {_questions.Next()} ");
            ShowSpinner(LimitToRemainingTime(QuestionTime));
            Console.WriteLine();
        }
    }
}