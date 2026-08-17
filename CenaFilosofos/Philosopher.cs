using System;
using System.Threading;

namespace CenaFilosofos
{
    public class Philosopher
    {
        private const int EatTime = 4000; //4 segs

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

        // se llama solo cuando es el turno de este filosofo por round robin
        public void Eat()
        {
            lock (LeftFork)
            lock (RightFork)
            {
                TimesEaten++;
                Console.WriteLine($"{Name} toma tenedor izquierdo {LeftFork.Id} y el derecho {RightFork.Id}, comida #{TimesEaten}");

                Thread.Sleep(EatTime);

                Console.WriteLine($"{Name} termino de comer");
            }
        }
    }
}
