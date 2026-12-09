using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private const int PointsPerLevel = 1000;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Keep pushing forward on your Eternal Quest. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter a number from 1 to 6.");
                    break;
            }
        }
    }

    private int GetLevel()
    {
        return (Math.Max(0, _score) / PointsPerLevel) + 1;
    }

    private string GetTitle(int level)
    {
        return level switch
        {
            1 => "Novice Seeker",
            2 => "Apprentice Striver",
            3 => "Steadfast Traveler",
            4 => "Disciple Knight",
            5 => "Radiant Champion",
            _ => "Eternal Legend"
        };
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string title = GetTitle(level);
        int xpInLevel = Math.Max(0, _score) % PointsPerLevel;
        int filledBars = (xpInLevel * 10) / PointsPerLevel;
        string progressBar = new string('#', filledBars) + new string('-', 10 - filledBars);

        Console.WriteLine();
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {level}: {title}  [{progressBar}] {xpInLevel}/{PointsPerLevel} XP to Level {level + 1}");
        Console.WriteLine();
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit Penalty)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine()?.Trim() ?? "";

        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = (Console.ReadLine() ?? "").Replace("|", "/").Trim();

        Console.Write("What is a short description of it? ");
        string description = (Console.ReadLine() ?? "").Replace("|", "/").Trim();

        string pointPrompt = typeChoice == "4"
            ? "How many points should be deducted each time this happens? "
            : "What is the amount of points associated with this goal? ";
        int points = ReadInt(pointPrompt, 1);

        switch (typeChoice)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1);
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ", 0);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record yet.");
            return;
        }

        ListGoalNames();
        int goalIndex = ReadInt("Which goal did you accomplish (or log)? ", 1, _goals.Count) - 1;

        int previousLevel = GetLevel();
        int pointChange = _goals[goalIndex].RecordEvent();
        _score = Math.Max(0, _score + pointChange);

        if (pointChange > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointChange} points!");
        }
        else if (pointChange < 0)
        {
            Console.WriteLine($"Logged bad habit. You lost {Math.Abs(pointChange)} points. Stay strong!");
        }

        int newLevel = GetLevel();
        if (newLevel > previousLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}: {GetTitle(newLevel)}! ***");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Save canceled: filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine($"File \"{filename}\" was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] typeAndData = lines[i].Split(':', 2);
            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split('|');

            switch (goalType)
            {
                case "SimpleGoal":
                    _goals.Add(new SimpleGoal(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        bool.Parse(parts[3])
                    ));
                    break;
                case "EternalGoal":
                    _goals.Add(new EternalGoal(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        int.Parse(parts[3])
                    ));
                    break;
                case "ChecklistGoal":
                    _goals.Add(new ChecklistGoal(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        int.Parse(parts[3]),
                        int.Parse(parts[4]),
                        int.Parse(parts[5])
                    ));
                    break;
                case "NegativeGoal":
                    _goals.Add(new NegativeGoal(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        int.Parse(parts[3])
                    ));
                    break;
            }
        }

        Console.WriteLine($"Goals loaded from {filename}.");
    }

    private int ReadInt(string prompt, int minValue = int.MinValue, int maxValue = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";

            if (int.TryParse(input, out int result) && result >= minValue && result <= maxValue)
            {
                return result;
            }

            if (maxValue == int.MaxValue)
            {
                Console.WriteLine($"Please enter a whole number of at least {minValue}.");
            }
            else
            {
                Console.WriteLine($"Please enter a whole number between {minValue} and {maxValue}.");
            }
        }
    }
}