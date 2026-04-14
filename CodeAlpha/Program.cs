using System.ComponentModel;

namespace code_Alpha
{

    class Program
    {
        static List<string> events = new List<string>();
        static List<string> registeration = new List<string>();
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1. Add Event");
                Console.WriteLine("2. Show Events");
                Console.WriteLine("3. Register User");
                Console.WriteLine("4. Show Registrations");
                Console.WriteLine("5. Exit");
                Console.WriteLine("choose");
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter event name:");
                        string eventName = Console.ReadLine();
                        AddEvent(eventName);
                        break;

                    case 2:
                        ShowEvents();
                        break;
                    case 3:
                        Console.WriteLine("Enter your name: ");
                        string user = Console.ReadLine();

                        Console.WriteLine("Enter your Event name: ");
                        string eventN = Console.ReadLine();

                        RegisterUser(user, eventN);
                        break;
                    case 4:
                        Showregisteration();
                        break;
                    case 5:
                        Console.WriteLine("Goodbye ");
                        return;

                    default:
                        Console.WriteLine("Invalid choice ");
                        break;
                }
            }
            static void AddEvent(string eventName)
            {
                events.Add(eventName);
            }

            static void ShowEvents()
            {
                Console.WriteLine("Events:");
                foreach (var e in events)
                {
                    Console.WriteLine(e);
                }
            }
            static void RegisterUser(string user, string eventName)
            {
                if (events.Contains(eventName))
                {
                    string record = user + "->" + eventName;
                    if (!registeration.Contains(record))
                    {
                        registeration.Add(record);
                        Console.WriteLine("Registeration Successful");
                    }
                    else
                    {
                        Console.WriteLine("You already register");
                    }
                }
                else
                {
                    Console.WriteLine("Event not found");
                }
            }
            static void Showregisteration()
            {
                Console.WriteLine("registeration:");
                foreach (var r in registeration)
                {
                    Console.WriteLine(r);
                }
            }

        }
    }
}
