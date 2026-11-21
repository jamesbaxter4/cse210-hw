using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("Eternal Quest");
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine();
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goal Names");
            Console.WriteLine("3. List Goal Details");
            Console.WriteLine("4. Record Event");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalNames();
                    break;
                case "3":
                    ListGoalDetails();
                    break;
                case "4":
                    RecordEvent();
                    break;
                case "5":
                    SaveGoals();
                    break;
                case "6":
                    LoadGoals();
                    break;
                case "7":
                    isRunning = false;
                    Console.WriteLine("Thanks for working on your Eternal Quest!");
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 through 7.");
                    break;
            }
        }
    }

    public void ListGoalNames()
    {
        Console.WriteLine();
        Console.WriteLine("Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        Console.WriteLine("Your Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }

        Console.WriteLine();
        Console.WriteLine($"Current score: {_score}");
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("What type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Select a goal type: ");
        string goalType = Console.ReadLine();

        if (goalType != "1" && goalType != "2" && goalType != "3")
        {
            Console.WriteLine("That is not a valid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        int points = ReadInt("What is the amount of points associated with this goal? ", 0);

        if (goalType == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (goalType == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadInt("How many times does this goal need to be accomplished? ", 1);
            int bonus = ReadInt("What is the bonus for completing it? ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }

        Console.WriteLine("Goal created successfully.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record. Create a goal first.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Which goal did you accomplish?");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }

        int selection = ReadInt("Select a goal number: ", 1, _goals.Count);
        Goal selectedGoal = _goals[selection - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No points were awarded.");
            return;
        }

        int pointsEarned = selectedGoal.RecordEvent();
        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You earned {pointsEarned} points.");
        Console.WriteLine($"Your new score is {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("Enter a filename to save to (press Enter for eternalquest.txt): ");
        string fileName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "eternalquest.txt";
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(fileName))
            {
                outputFile.WriteLine($"Score|{_score}");

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine($"Goals successfully saved to {fileName}.");
        }
        catch (IOException)
        {
            Console.WriteLine("The file could not be saved. Check the filename and try again.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("You do not have permission to write to that location.");
        }
    }

    public void LoadGoals()
    {
        Console.Write("Enter a filename to load from (press Enter for eternalquest.txt): ");
        string fileName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "eternalquest.txt";
        }

        if (!File.Exists(fileName))
        {
            Console.WriteLine("That save file could not be found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(fileName);
            List<Goal> loadedGoals = new List<Goal>();
            int loadedScore = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');

                if (parts[0] == "Score" && parts.Length == 2)
                {
                    if (!int.TryParse(parts[1], out loadedScore))
                    {
                        Console.WriteLine("The saved score was invalid. Loading score as zero.");
                        loadedScore = 0;
                    }
                }
                else
                {
                    Goal loadedGoal = CreateGoal(line);

                    if (loadedGoal != null)
                    {
                        loadedGoals.Add(loadedGoal);
                    }
                    else
                    {
                        Console.WriteLine("A saved goal could not be read and was skipped.");
                    }
                }
            }

            _goals = loadedGoals;
            _score = loadedScore;
            Console.WriteLine($"Loaded {_goals.Count} goals. Your score is {_score} points.");
        }
        catch (IOException)
        {
            Console.WriteLine("The file could not be read.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("You do not have permission to read that file.");
        }
    }

    private Goal CreateGoal(string goalData)
    {
        string[] parts = goalData.Split('|');

        try
        {
// DECODING
            if (parts[0] == "SimpleGoal" && parts.Length == 5)
            {
                string name = Goal.Decode(parts[1]);
                string description = Goal.Decode(parts[2]);
                int points = int.Parse(parts[3]);
                bool isComplete = bool.Parse(parts[4]);

                return new SimpleGoal(name, description, points, isComplete);
            }
            else if (parts[0] == "EternalGoal" && parts.Length == 4)
            {
                string name = Goal.Decode(parts[1]);
                string description = Goal.Decode(parts[2]);
                int points = int.Parse(parts[3]);

                return new EternalGoal(name, description, points);
            }
            else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
            {
                string name = Goal.Decode(parts[1]);
                string description = Goal.Decode(parts[2]);
                int points = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int bonus = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);

                if (target < 1 || points < 0 || bonus < 0)
                {
                    return null;
                }

                return new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
            }
        }
        catch (FormatException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }

        return null;
    }

    private int ReadInt(string prompt, int minimum)
    {
        return ReadInt(prompt, minimum, int.MaxValue);
    }

    private int ReadInt(string prompt, int minimum, int maximum)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a whole number between {minimum} and {maximum}.");
        }
    }
}
