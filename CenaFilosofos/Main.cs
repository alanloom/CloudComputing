using System;
using System.Threading;

namespace CenaFilosofos
{
    // reparte turnos entre filosofo y termina la cena cuando no hay comida
    class Application
    {
        private const int NumPhilosophers = 5;
        private const int FoodLimit = 100;
        private const int PointsPerMeal = 5;

        private static readonly object foodLock = new object();
        private static int mealsRemaining = FoodLimit / PointsPerMeal;
        private static int foodServed = 0;
        private static bool dinnerOver = false;

        static void Main(string[] args)
        {
            Fork[] forks = new Fork[NumPhilosophers];
            for (int i = 0; i < NumPhilosophers; i++)
                forks[i] = new Fork(i);

            string[] names = { "filosofo 1", "filosofo 2", "filosofo 3", "filosofo 4", "filosofo 5" };
            Philosopher[] philosophers = new Philosopher[NumPhilosophers];
            for (int i = 0; i < NumPhilosophers; i++)
            {
                Fork left = forks[i];
                Fork right = forks[(i + 1) % NumPhilosophers];
                philosophers[i] = new Philosopher(i, names[i], left, right);
            }

            Console.WriteLine("Cena de  Filosofos");
            Console.WriteLine($"Filosofos: {NumPhilosophers}, comida: {FoodLimit} puntos\n");

            Thread[] threads = new Thread[NumPhilosophers];
            for (int i = 0; i < NumPhilosophers; i++)
            {
                Philosopher p = philosophers[i];
                threads[i] = new Thread(() => RunPhilosopher(p));
                threads[i].Start();
            }

            foreach (var t in threads)
                t.Join();

            Console.WriteLine("no hay comida");
            foreach (var p in philosophers)
                Console.WriteLine($"{p.Name} comio {p.TimesEaten} veces.");
        }

        private static void RunPhilosopher(Philosopher p)
        {
            while (true)
            {
                lock (foodLock)
                {
                    if (dinnerOver)
                        return;
                }

                p.Think();

                // no tener mas comidas del total
                lock (foodLock)
                {
                    if (dinnerOver || mealsRemaining <= 0)
                    {
                        dinnerOver = true;
                        return;
                    }

                    mealsRemaining--;
                    if (mealsRemaining == 0)
                        dinnerOver = true;
                }

                p.Eat();

                // orden es: tomar tenedor, terminar, comida servida
                lock (foodLock)
                {
                    foodServed += PointsPerMeal;
                    Console.WriteLine($"Comida servida: {foodServed}/{FoodLimit}\n");
                }
            }
        }
    }
}
