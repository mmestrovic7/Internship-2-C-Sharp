using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;

namespace FuelConsumptionTrackingApp
{
    internal class Program
    {
        static Dictionary<int, Tuple<string, string, DateTime, List<int>>> users = new Dictionary<int, Tuple<string, string, DateTime, List<int>>>();
        static Dictionary<int, Tuple<int, DateTime, double, double, double, double>> trips = new Dictionary<int, Tuple<int, DateTime, double, double, double, double>>();
        static int nextUserId = 1;
        static int nextTripId = 1;
        static void Main(string[] args)
        {
            initializeUsersAndTrips();
            mainMenu();
        }
        static void initializeUsersAndTrips()
        {
            addUser("Marija", "Meštrović", new DateTime(2001, 6, 30));
            addUser("Mia", "Barada", new DateTime(1985, 8, 22));
            addUser("Zorzi", "Šimunov", new DateTime(2000, 3, 10));

            addTrip(1, new DateTime(2025, 10, 1), 150, 12, 1.45);
            addTrip(1, new DateTime(2023, 10, 15), 200, 16, 1.21);
            addTrip(2, new DateTime(2024, 10, 8), 180, 14, 1.32);
            addTrip(2, new DateTime(2025, 10, 20), 50, 4, 1.49);
            addTrip(3, new DateTime(2025, 10, 10), 100, 8, 1.67);
        }

        static void addUser(string firstName, string lastName, DateTime dateOfBirth)
        {
            var tripIds = new List<int>();
            users[nextUserId] = new Tuple<string, string, DateTime, List<int>>(firstName, lastName, dateOfBirth, tripIds);
            nextUserId++;
        }

        static void addTrip(int userId, DateTime tripDate, double kilometers, double fuelLiters, double pricePerLiter)
        {
            var totalCost = fuelLiters * pricePerLiter;
            trips[nextTripId] = new Tuple<int, DateTime, double, double, double, double>(userId, tripDate, kilometers, fuelLiters, pricePerLiter, totalCost);
            users[userId].Item4.Add(nextTripId);
            nextTripId++;
        }

        static int validIntegerInput()
        {
            int intInput;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out intInput) && intInput >= 0)
                    return intInput;

                Console.Write("Neispravan unos, unesi pozitivan broj: ");
            }
        }

        static int validIntegerInput(int min, int max)
        {
            int intInput;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out intInput) && intInput >= min && intInput <= max)
                    return intInput;

                Console.Write($"Neispravan unos, unesi broj {min}-{max}: ");
            }
        }
        static void mainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("APLIKACIJA ZA EVIDENCIJU GORIVA");
                Console.WriteLine("================================");
                Console.WriteLine("1 - Korisnici");
                Console.WriteLine("2 - Putovanja");
                Console.WriteLine("0 - Izlaz iz aplikacije");
                Console.WriteLine();
                Console.Write("\nOdabir: ");

                var choice = validIntegerInput(0, 2);

                switch (choice)
                {
                    case 1:
                        usersMenu();
                        break;
                    case 2:
                        tripsMenu();
                        break;
                    case 0:
                        Console.WriteLine("\nHvala na korištenju aplikacije!");
                        return;
                }
            }
        }
        static void usersMenu()
        {
            while (true)
            {
                var choice = validIntegerInput(0, 0);

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("\nHvala na korištenju aplikacije!");
                        return;
                }
            }
        }
        static void tripsMenu()
        {
            while (true)
            {
                var choice = validIntegerInput(0, 0);

                switch (choice)
                {
                    case 0:
                        Console.WriteLine("\nHvala na korištenju aplikacije!");
                        return;
                }
            }
        }
    }
}
