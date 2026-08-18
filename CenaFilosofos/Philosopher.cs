using System;
using System.Threading;

namespace CenaFilosofos
{
    public class Philosopher
    {
        private const int EatTime = 4000; //4 segs
        private const int MinThinkTime = 500;
        private const int MaxThinkTime = 3000;

        private static readonly Random rng = new Random();

        public int Id { get; }
        public string Name { get; }
        public Fork LeftFork { get; }
        public Fork RightFork { get; }
        public int TimesEaten { get; private set; }

        public Philosopher(int id, string name, Fork leftFork, Fork rightFork)
        {
            Id = id;
            Name = name;
            LeftFork = leftFork;
            RightFork = rightFork;
        }

        // random time antes de intentar comer
        public void Think()
        {
            int thinkTime = rng.Next(MinThinkTime, MaxThinkTime);
            Console.WriteLine($"{Name} esta pensando ({thinkTime} ms)...");
            Thread.Sleep(thinkTime);
        }

        public void Eat()
        {
            Fork first = LeftFork.Id < RightFork.Id ? LeftFork : RightFork;
            Fork second = LeftFork.Id < RightFork.Id ? RightFork : LeftFork;

            lock (first)
            lock (second)
            {
                TimesEaten++;
                Console.WriteLine($"{Name} toma tenedor izquierdo {LeftFork.Id} y el derecho {RightFork.Id}, comida #{TimesEaten}");

                Thread.Sleep(EatTime);

                Console.WriteLine($"{Name} termino de comer");
            }
        }
    }
}
