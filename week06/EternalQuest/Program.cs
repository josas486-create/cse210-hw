using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        // Creative addition:
        // I added a level system that allows users to level up
        // as they earn more points. Every 500 points increases
        // the user's level, giving them another achievement to work towards.

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nWelcome to the Eternal Quest Program!");
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Display Score");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Create New Goal");
            Console.WriteLine("4. Record Goal Completion");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("\nSelect an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    manager.DisplayScore();
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.CreateGoal();
                    break;

                case "4":
                    manager.RecordGoal();
                    break;

                case "5":
                    manager.SaveGoals();
                    break;

                case "6":
                    manager.LoadGoals();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest. Keep working towards your goals!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}