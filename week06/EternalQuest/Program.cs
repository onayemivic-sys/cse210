using System;
/*creativity and exceeding requirements
1. I SET A DAILY REMINDER: the program displays a daily reminder when the user opens it for the first time each day. It also suggests an unfinished goal to encourage consistent progress.
2.Positive encouragement : Every goal has a personal reason explaining why it is important.After successfully recording progress the program displays this reason and a randomly selected motivational message.
3Level setting : Users earn points for every 500 points earned. This adds to another gamification feature that encourages users to continue achieving their goals.

these feature makes the program more engaging and help users remain motivated while working towards their goals.

*/
class Program
{
    static void Main(string[] args)
    {
        // Load existing goals and score.
        GoalManager manager = GoalManager.Load();

        Console.WriteLine("==================================");
        Console.WriteLine("       WELCOME TO ETERNAL QUEST");
        Console.WriteLine("==================================");

        // CREATIVE FEATURE 1: Daily reminder.
        // The reminder appears once per calendar day.
        if (manager.ShouldShowReminder())
        {
            Console.WriteLine("\nDAILY REMINDER:");
            Console.WriteLine("Remember to work on your goals today!");
            Console.WriteLine("Small and consistent efforts lead to great progress.");

            // Display an unfinished goal if one exists.
            foreach (Goal goal in manager.Goals)
            {
                if (!goal.IsComplete)
                {
                    Console.WriteLine("Today's goal: " + goal.Name);
                    break;
                }
            }

            manager.Save();
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. View all goals");
            Console.WriteLine("3. Record goal progress");
            Console.WriteLine("4. View score and level");
            Console.WriteLine("5. Save progress");
            Console.WriteLine("6. Exit");
            Console.WriteLine("===============================");

            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    manager.Save();
                    break;

                case "2":
                    DisplayGoals(manager);
                    break;

                case "3":
                    RecordGoal(manager);
                    break;

                case "4":
                    DisplayScore(manager);
                    break;

                case "5":
                    manager.Save();
                    Console.WriteLine("Your progress has been saved!");
                    break;

                case "6":
                    manager.Save();
                    Console.WriteLine("\nYour progress has been saved.");
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    // Create a new goal.
    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\n--- CREATE A NEW GOAL ---");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Choose the type of goal: ");

        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Goal name cannot be empty.");
            return;
        }

        Console.Write("Why is completing this goal important to you? ");
        string reason = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(reason))
        {
            Console.WriteLine("Please provide a positive reason for your goal.");
            return;
        }

        int points = ReadPositiveInt("Enter the points for this goal: ");

        Goal newGoal;

        if (type == "1")
        {
            newGoal = new SimpleGoal(name, reason, points);
        }
        else if (type == "2")
        {
            newGoal = new EternalGoal(name, reason, points);
        }
        else
        {
            int target = ReadPositiveInt(
                "How many times must you complete this goal? ");

            int bonus = ReadPositiveInt(
                "Enter the completion bonus points: ");

            newGoal = new ChecklistGoal(
                name, reason, points, target, bonus);
        }

        manager.AddGoal(newGoal);

        Console.WriteLine("\nYour new goal has been created!");
    }

    // Display all goals.
    static void DisplayGoals(GoalManager manager)
    {
        Console.WriteLine("\n========== YOUR GOALS ==========");

        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < manager.Goals.Count; i++)
        {
            Console.WriteLine(
                (i + 1) + ". " + manager.Goals[i].GetProgress());
        }

        Console.WriteLine("================================");
    }

    // Record an event for a selected goal.
    static void RecordGoal(GoalManager manager)
    {
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("\nYou need to create a goal first.");
            return;
        }

        DisplayGoals(manager);

        int choice = ReadPositiveInt(
            "\nWhich goal did you accomplish? Enter its number: ");

        int pointsEarned = manager.RecordGoal(choice - 1);

        if (pointsEarned == -1)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        if (pointsEarned == 0)
        {
            Console.WriteLine(
                "This goal has already been completed. No more points can be earned.");
            return;
        }

        Console.WriteLine("\nCongratulations! You made progress!");
        Console.WriteLine("Points earned: " + pointsEarned);

        // CREATIVE FEATURE 2:
        // Give the user a positive reason to continue working.
        Goal selectedGoal = manager.Goals[choice - 1];

        Console.WriteLine("\nYOUR REASON FOR THIS GOAL:");
        Console.WriteLine(selectedGoal.Reason);

        string[] encouragements =
        {
            "Every small step brings you closer to your dreams!",
            "Your consistency today creates a better tomorrow!",
            "You are making progress. Keep believing in yourself!",
            "Great achievements begin with small efforts!",
            "Don't give up. Every effort you make matters!"
        };

        Random random = new Random();

        Console.WriteLine("\n" +
            encouragements[random.Next(encouragements.Length)]);

        Console.WriteLine("Your current score: " + manager.Score);

        Console.WriteLine("Your current level: " + manager.Level);

        // Automatically save the progress.
        manager.Save();
    }

    // Display score and level.
    static void DisplayScore(GoalManager manager)
    {
        Console.WriteLine("\n========== YOUR ACHIEVEMENTS ==========");
        Console.WriteLine("Total points: " + manager.Score);
        Console.WriteLine("Current level: " + manager.Level);
        Console.WriteLine("Points needed for next level: " +
            (manager.Level * 500 - manager.Score));
        Console.WriteLine("=======================================");
    }

    // Make sure the user enters a positive number.
    static int ReadPositiveInt(string message)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out number) && number > 0)
            {
                return number;
            }

            Console.WriteLine("Please enter a valid positive number.");
        }
    }
}