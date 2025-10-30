using System;

namespace TaskQueue
{
    internal class Program
    {
        /// <summary>
        /// Task manager class containing task queue
        /// and methods like add task,delete task,display task
        /// </summary>
        class TaskManager
        {
            public string? Task { get; set; }
            Queue<string> Tasks = new Queue<string>();


            /// <summary>
            /// Method to enqueue the task queue
            /// </summary>
            public void AddTask()
            {
                if (!string.IsNullOrWhiteSpace(Task))
                {
                    Tasks.Enqueue(Task);
                    Console.WriteLine($"Task added: {Task}");
                }
                else
                {
                    Console.WriteLine("Task cannot be empty!");
                }
            }

            /// <summary>
            /// Method to dequeue the task queue
            /// </summary>
            public void DeleteTask()
            {
                if (Tasks.Count > 0)
                {
                    string finished = Tasks.Dequeue();
                    Console.WriteLine($"Task completed: {finished}");
                }
                else
                {
                    Console.WriteLine("No tasks to remove!");
                }
            }

            /// <summary>
            /// method to display the task queue
            /// </summary>
            public void DisplayTask()
            {
                if (Tasks.Count == 0)
                {
                    Console.WriteLine("No tasks in the queue!");
                    return;
                }

                Console.WriteLine("\nCurrent Tasks:");
                foreach (string t in Tasks)
                {
                    Console.WriteLine($"{t}");
                }
            }
        }

        /// <summary>
        /// main  method that handles user input and invoke the taskmanager class
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();
            string? input;

            Console.WriteLine("Ultimate Task Manager for your daily tasks");

            do
            {
                Console.WriteLine("\n1. Add Task");
                Console.WriteLine("2. Finish Task");
                Console.WriteLine("3. List All Tasks");
                Console.WriteLine("4. Exit");
                Console.Write("Enter (1/2/3/4): ");
                input = Console.ReadLine()?.Trim().ToLower();

                //selects the user input and forward to the cases accordingly
                switch (input)
                {
                    case "1":
                        Console.Write("Enter the task you want to queue: ");
                        string task = Console.ReadLine() ?? string.Empty;
                        manager.Task = task;
                        manager.AddTask();
                        manager.DisplayTask();
                        break;

                    case "2":
                        manager.DeleteTask();
                        manager.DisplayTask();
                        break;

                    case "3":
                        manager.DisplayTask();
                        break;

                    case "4":
                    case "exit":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Please enter a valid input (1/2/3/4 or 'exit')");
                        break;
                }

            } while (true);
        }
    }
}
