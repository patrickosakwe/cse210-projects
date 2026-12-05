
using System;
using System.Collections.Generic;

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
        int choice = 0;

        while (choice != 6)
        {
            DisplayPlayerInfo();

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        CreateGoal();
                        break;
                    case 2:
                        ListGoalDetails();
                        break;
                    case 3:
                        Console.Write("Enter filename: ");
                        SaveGoals(Console.ReadLine());
                        break;
                    case 4:
                        Console.Write("Enter filename: ");
                        LoadGoals(Console.ReadLine());
                        break;
                    case 5:
                        RecordEvent();
                        break;
                    case 6:
                        Console.WriteLine("Thanks for playing Eternal Quest!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
                choice = 0;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        string level;

        if (_score < 500)
        {
            level = "Beginner";
        }
        else if (_score < 1500)
        {
            level = "Goal Explorer";
        }
        else if (_score < 3000)
        {
            level = "Champion";
        }
        else
        {
            level = "Eternal Quest Master";
        }

        Console.WriteLine("\n========== PLAYER STATUS ==========");
        Console.WriteLine($"Total Points: {_score}");
        Console.WriteLine($"Achievement Level: {level}");
        Console.WriteLine("===================================");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");
        string choice = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description? ");
        string description = Console.ReadLine();

        Console.Write("How many points is this goal worth? ");
        int points = int.Parse(Console.ReadLine());

        if (choice == "1")
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == "2")
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == "3")
        {
            Console.Write("How many times must this goal be completed? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for completing it? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus);

            _goals.Add(goal);
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        Console.WriteLine("\nWhich goal did you accomplish?");

        ListGoalNames();

        Console.Write("Enter the number of the goal: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int choice))
        {
            if (choice >= 1 && choice <= _goals.Count)
            {
                Goal selectedGoal = _goals[choice - 1];

                int pointsEarned = selectedGoal.RecordEvent();

                _score += pointsEarned;

                Console.WriteLine($"Congratulations! You earned {pointsEarned} points.");
                Console.WriteLine($"Your new score is {_score} points.");
            }
            else
            {
                Console.WriteLine("Invalid goal number.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            // Save the player's current score first.
            outputFile.WriteLine(_score);

            // Save each goal.
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }


    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        _goals.Clear();

        using (StreamReader inputFile = new StreamReader(filename))
        {
            // Load the player's score.
            string scoreLine = inputFile.ReadLine();

            if (int.TryParse(scoreLine, out int savedScore))
            {
                _score = savedScore;
            }

            string line;

            // Read each saved goal.
            while ((line = inputFile.ReadLine()) != null)
            {
                string[] parts = line.Split('|');

                if (parts[0] == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]));

                    if (bool.Parse(parts[4]))
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
                else if (parts[0] == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]));

                    _goals.Add(goal);
                }
                else if (parts[0] == "ChecklistGoal")
                {
                    ChecklistGoal goal = new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[4]),
                        int.Parse(parts[6]));

                    int completed = int.Parse(parts[5]);

                    for (int i = 0; i < completed; i++)
                    {
                        goal.RecordEvent();
                    }

                    _goals.Add(goal);
                }
            }
        }

        Console.WriteLine("Goals loaded successfully!");
    }
}

