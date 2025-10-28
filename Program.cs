using System;
using System.Collections.Generic;
using System.Text;

namespace task_2_2
{
    public abstract class Worker
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int WorkDay { get; set; }

        public Worker(string name)
        {
            Name = name;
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
            : base(name)
        {
            Position = "developer";
            WorkDay = workDay;
        }

        public override void FillWorkDay()
        {
            Console.WriteLine($"\nworkday: {Name} ({Position})");
            WriteCode();
            Call();
            Relax();
            WriteCode();
        }
    }
    public class Manager : Worker
    {
        private readonly Random _random;

        public Manager(string name, int workDay)
            : base(name)
        {
            Position = "manager";
            WorkDay = workDay;
            _random = new Random();
        }

        public override void FillWorkDay()
        {
            Console.WriteLine($"\nworkday: {Name} ({Position})");

            int calls1 = _random.Next(1, 11);
            Console.WriteLine($"(random: {calls1} calls)");
            for (int i = 0; i < calls1; i++)
            {
                Call();
            }

            Relax();

            int calls2 = _random.Next(1, 6);
            Console.WriteLine($"(random: {calls2} calls after rest)");
            for (int i = 0; i < calls2; i++)
            {
                Call();
            }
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
            Console.WriteLine($" worker {worker.Name} ({worker.Position}) is added {Name}.");
        }

        public void ShowTeamInfo()
        {
            Console.WriteLine($"\n INFORMATION ABOUT TEAM: {Name} ");
            Console.WriteLine("workers:");
            foreach (var worker in workers)
            {
                Console.WriteLine($"- {worker.Name} ({worker.Position})");
            }
        }

        public void ShowDetailedInfo()
        {
            Console.WriteLine($"\n FULL INFORMATION ABOUT TEAM : {Name} ");
            foreach (var worker in workers)
            {
                Console.WriteLine($" {worker.Name} - {worker.Position} - {worker.WorkDay} work days");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Developer dev1 = new Developer("Victor", 22);
            Developer dev2 = new Developer("Shasha", 18);

            Manager manager1 = new Manager("Alex", 15);
            Manager manager2 = new Manager("Mary", 20);

            dev1.FillWorkDay();
            manager1.FillWorkDay();
            manager2.FillWorkDay();

            Console.WriteLine("\n\nTEAM MANAGEMENT");
            Team team = new Team("new Development Team");

            team.AddWorker(dev1);
            team.AddWorker(dev2);
            team.AddWorker(manager1);
            team.AddWorker(manager2);

            team.ShowTeamInfo();
            team.ShowDetailedInfo();

            Console.WriteLine("\n\nexit");
            Console.ReadKey();
        }
    }
}