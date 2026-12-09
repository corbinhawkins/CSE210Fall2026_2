using System;

class Program
{
    static void Main()
    {
        // Exceeds the requirements: prompts and reflection questions are drawn
        // without repeats until each pool is used up, even after returning to the menu
        Activity[] activities =
        {
            new BreathingActivity(),
            new ReflectionActivity(),
            new ListingActivity()
        };

        while (true)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > 4)
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
                Console.WriteLine();
                continue;
            }

            if (choice == 4)
            {
                return;
            }

            Console.WriteLine();
            activities[choice - 1].Run();
        }
    }
}