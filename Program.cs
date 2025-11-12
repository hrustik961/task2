namespace task_2_2
{
    public abstract class Worker
    {
        public string Name { get; set; }
        public string Position { get; set; } = string.Empty;
        public int WorkDay { get; set; }

        public Worker(string name, int workDay)
        {
            Name = name;
            WorkDay = workDay;
        }

        public void Call()
        {
            Console.WriteLine($" {Name} ({Position}) got call");
        }

        public void WriteCode()
        {
            Console.WriteLine($" {Name} writes code");
        }

        public void Relax()
        {
            Console.WriteLine($" {Name} rests");
        }

        public abstract void FillWorkDay();
    }

    public class Developer : Worker
    {
        public Developer(string name, int workDay)
            : base(name, workDay)
        {
            Position = "developer";
        }

        public override void FillWorkDay()
        {
            Console.WriteLine($"\nWorkday Start: {Name} ({Position}) ");
            WriteCode();
            Call();
            Relax();
            WriteCode();
            Console.WriteLine($"Workay End: {Name}");
        }
    }

    public class Manager : Worker
    {
        private readonly Random _random;

        public Manager(string name, int workDay)
            : base(name, workDay)
        {
            Position = "manager";
            _random = new Random();
        }

        public override void FillWorkDay()
        {
            Console.WriteLine($"\nWorkday Start: {Name} ({Position})");

            int calls1 = _random.Next(1, 11);
            Console.WriteLine($"(Random: {calls1} initial calls)");
            for (int i = 0; i < calls1; i++)
            {
                Call();
            }

            Relax();

            int calls2 = _random.Next(1, 10);
            Console.WriteLine($"(Random: {calls2} calls after rest)");
            for (int i = 0; i < calls2; i++)
            {
                Call();
            }
            Console.WriteLine($"Workday End: {Name}");
        }
    }

    public class Team
    {
        public string Name { get; private set; }
        private List<Worker> workers;

        public Team(string name)
        {
            Name = name;
            workers = new List<Worker>();
        }

        public void AddWorker(Worker worker)
        {
            workers.Add(worker);
            Console.WriteLine($"Worker {worker.Name} ({worker.Position}) is added to team {Name}.");
        }

        public List<Worker> GetWorkers()
        {
            return workers;
        }

        public void ShowTeamInfo()
        {
            Console.WriteLine($"\nInformation About Team: {Name}");
            if (workers.Count == 0)
            {
                Console.WriteLine("team is empty");
                return;
            }
            Console.WriteLine("Workers:");
            foreach (var worker in workers)
            {
                Console.WriteLine($"- {worker.Name} - {worker.Position}");
            }
        }

        public void ShowDetailedInfo()
        {
            Console.WriteLine($"\nFull Information About Team: {Name}");
            if (workers.Count == 0)
            {
                Console.WriteLine("team is empty");
                return;
            }
            foreach (var worker in workers)
            {
                Console.WriteLine($" > {worker.Name} - {worker.Position} - {worker.WorkDay} work days");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Team team = new Team("Development Team");
            Random random = new Random();

            Console.WriteLine("Team Management Console");
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine("  add <Name> <Position> - Add a new worker (Position: developer, manager)");
            Console.WriteLine("  info                  - Show team workers' names and positions");
            Console.WriteLine("  full                  - Show detailed info (Name, Position, WorkDay)");
            Console.WriteLine("  workday <Name>        - Run the workday simulation for a specific worker");
            Console.WriteLine("  exit                  - Exit the program");

            while (true)
            {
                Console.Write("\nEnter command: ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrEmpty(input))
                {
                    continue;
                }

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                try
                {
                    switch (command)
                    {
                        case "add":
                            if (parts.Length == 3)
                            {
                                string name = parts[1];
                                string position = parts[2].ToLower();

                                int workDays = random.Next(15, 25);
                                Worker newWorker = null;

                                if (position == "developer")
                                {
                                    newWorker = new Developer(name, workDays);
                                }
                                else if (position == "manager")
                                {
                                    newWorker = new Manager(name, workDays);
                                }
                                else
                                {
                                    Console.WriteLine($" Error: Unknown position '{parts[2]}'. Use 'developer' or 'manager'.");
                                    continue;
                                }

                                team.AddWorker(newWorker);
                            }
                            else
                            {
                                Console.WriteLine("Usage: add <Name> <Position>");
                            }
                            break;

                        case "info":
                            team.ShowTeamInfo();
                            break;

                        case "full":
                            team.ShowDetailedInfo();
                            break;

                        case "workday":
                            if (parts.Length == 2)
                            {
                                string nameToFind = parts[1];

                                Worker worker = team.GetWorkers().FirstOrDefault(w => w.Name.Equals(nameToFind, StringComparison.OrdinalIgnoreCase));

                                if (worker != null)
                                {
                                    worker.FillWorkDay();
                                }
                                else
                                {
                                    Console.WriteLine($"Error: Worker '{nameToFind}' is  not found in the team.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Usage: workday <Name>");
                            }
                            break;

                        case "exit":
                            Console.WriteLine("\nbye!");
                            return;

                        default:
                            Console.WriteLine($"Unknown command: {command}");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }
            }
        }
    }
}