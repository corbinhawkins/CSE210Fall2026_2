using System;
using System.Text;

class ListingActivity : Activity
{
    private static readonly TimeSpan InputPollInterval = TimeSpan.FromMilliseconds(20);

    private readonly PromptDeck _prompts = new PromptDeck(
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?");

    public ListingActivity()
        : base(
            "Listing",
            "This activity will help you reflect on the good things in your life " +
            "by listing as many examples as you can in a given area.")
    {
    }

    protected override bool PrepareActivity()
    {
        if (Console.IsInputRedirected)
        {
            Console.WriteLine("The listing exercise requires an interactive terminal.");
            return false;
        }

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"  --- {_prompts.Next()} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountdown(TimeSpan.FromSeconds(5));
        Console.WriteLine("Press Enter after each item.");
        return true;
    }

    protected override void RunActivity()
    {
        StringBuilder item = new StringBuilder();
        int itemCount = 0;
        Console.Write("> ");

        // Poll for keystrokes so the timer can finish even if the user
        // stops typing or leaves an item unfinished.
        while (TimeRemaining > TimeSpan.Zero)
        {
            if (!Console.KeyAvailable)
            {
                Pause(LimitToRemainingTime(InputPollInterval));
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (TimeRemaining <= TimeSpan.Zero)
            {
                break;
            }

            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    if (!string.IsNullOrWhiteSpace(item.ToString()))
                    {
                        itemCount++;
                    }

                    item.Clear();
                    Console.WriteLine();
                    Console.Write("> ");
                    break;

                case ConsoleKey.Backspace:
                    if (item.Length > 0)
                    {
                        item.Length--;
                        Console.Write("\b \b");
                    }

                    break;

                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        item.Append(key.KeyChar);
                        Console.Write(key.KeyChar);
                    }

                    break;
            }
        }

        Console.WriteLine();
        string unit = itemCount == 1 ? "item" : "items";
        Console.WriteLine($"You listed {itemCount} {unit}!");
    }
}