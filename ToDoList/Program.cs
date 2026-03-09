using System;
using System.Collections.Generic;

class TodoApp
{
    static void Main()
    {
        List<string> tasks = new List<string>();
        string input;

        do
        {
            Console.WriteLine("\n1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Exit");
            Console.Write("Choose: ");
            input = Console.ReadLine();

            if (input == "1")
            {
                Console.Write("Enter task: ");
                tasks.Add(Console.ReadLine());
            }
            else if (input == "2")
            {
                Console.WriteLine("\nYour Tasks:");
                for (int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
            }

        } while (input != "3");
    }
}
