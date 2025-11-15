using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;

namespace Internship_2_C_Sharp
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
        static double validDoubleInput()
        {
            double doubleInput;
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out doubleInput) && doubleInput > 0)
                    return doubleInput;

                Console.Write("Neispravan unos, unesi pozitivan decimalan broj: ");
            }
        }
        static DateTime validDateInput()
        {
            DateTime dateInput;
            while (true)
            {
                if (DateTime.TryParse(Console.ReadLine(), out dateInput))
                {
                    if (dateInput.Year > 2025)
                    {
                        Console.Write("Godina ne može biti veća od 2025! Unesi ponovo: ");
                        continue;
                    }
                    if (dateInput > DateTime.Today)
                    {
                        Console.Write("Datum ne može biti u budućnosti! Unesi ponovo: ");
                        continue;
                    }
                    return dateInput;
                }
                Console.Write("Neispravan format datuma! Unesi ponovo (YYYY-MM-DD): ");
            }
        }

        static string validStringInput()
        {
            while (true)
            {
                var input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.Write("Unos ne može biti prazan! Pokušaj ponovo: ");
            }
        }
        static int getUserIdFromList()
        {
            int id;
            while (true)
            {
                id = validIntegerInput();
                if (users.ContainsKey(id))
                    return id;

                Console.Write("Korisnik s tim ID-em ne postoji! Unesi postojeći ID: ");
            }
        }
        static int getTripIdFromList()
        {
            int id;
            while (true)
            {
                id = validIntegerInput();
                if (trips.ContainsKey(id))
                    return id;

                Console.Write("Putovanje s tim ID-em ne postoji! Unesi postojeći ID: ");
            }
        }
        static bool confirmAction(string message)
        {
            Console.Write($"{message} (da/ne): ");
            return Console.ReadLine()?.ToLower() == "da";
        }

        static void waitForAnyKey()
        {
            Console.WriteLine("\n(čeka se any key od korisnika..)");
            Console.ReadKey();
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
            Console.Clear();
            Console.WriteLine("KORISNICI");
            Console.WriteLine("1 - Unos novog korisnika");
            Console.WriteLine("2 - Brisanje korisnika");
            Console.WriteLine("3 - Uređivanje korisnika");
            Console.WriteLine("4 - Pregled svih korisnika");
            Console.WriteLine("0 - Povratak na glavni izbornik");
            Console.Write("\nOdabir: ");

            var choice = validIntegerInput(0, 4);

            switch (choice)
            {
                case 1:
                    createUser();
                    break;
                case 2:
                    deleteUserMenu();
                    break;
                case 3:
                    editUser();
                    break;
                case 4:
                    printUsersMenu();
                    break;
                case 0:
                    return;
            }
        }
        static void createUser()
        {
            Console.Clear();
            Console.WriteLine("UNOS NOVOG KORISNIKA");
            Console.WriteLine();

            Console.Write("Unesite ime: ");
            var firstName = validStringInput();

            Console.Write("Unesite prezime: ");
            var lastName = validStringInput();

            Console.Write("Unesite datum rođenja (YYYY-MM-DD): ");
            var dateOfBirth = validDateInput();

            addUser(firstName, lastName, dateOfBirth);
            Console.WriteLine("\nKorisnik uspješno dodan!");

            waitForAnyKey();
        }
        static void deleteUserMenu()
        {
            Console.Clear();
            Console.WriteLine("BRISANJE KORISNIKA");
            Console.WriteLine("1 - Po ID-u");
            Console.WriteLine("2 - Po imenu i prezimenu");
            Console.WriteLine("0 - Odustani");
            Console.Write("\nOdabir: ");

            var choice = validIntegerInput(0, 2);

            switch (choice)
            {
                case 1:
                    deleteUserById();
                    break;
                case 2:
                    deleteUserByName();
                    break;
                case 0:
                    return;
            }
        }
        static void deleteUserById()
        {
            printUsers();
            Console.Write("\nUnesite ID korisnika: ");
            var userId = getUserIdFromList();

            var user = users[userId];
            if (confirmAction($"Jeste li sigurni da želite izbrisati korisnika {user.Item1} {user.Item2}?"))
            {
                foreach (var tripId in user.Item4.ToList())
                {
                    trips.Remove(tripId);
                }
                users.Remove(userId);
                Console.WriteLine("\nKorisnik uspješno izbrisan!");
            }
            else
            {
                Console.WriteLine("\nBrisanje otkazano.");
            }
            waitForAnyKey();
        }
        static void deleteUserByName()
        {
            printUsers();
            Console.Write("\nUnesite ime: ");
            var firstName = validStringInput();
            Console.Write("Unesite prezime: ");
            var lastName = validStringInput();

            var userEntry = users.FirstOrDefault(u => 
                u.Value.Item1.Equals(firstName, StringComparison.OrdinalIgnoreCase) && 
                u.Value.Item2.Equals(lastName, StringComparison.OrdinalIgnoreCase));

            if (userEntry.Key != 0)
            {
                if (confirmAction($"Jeste li sigurni da želite izbrisati korisnika {userEntry.Value.Item1} {userEntry.Value.Item2}?"))
                {
                    foreach (var tripId in userEntry.Value.Item4.ToList())
                    {
                        trips.Remove(tripId);
                    }
                    users.Remove(userEntry.Key);
                    Console.WriteLine("\nKorisnik uspješno izbrisan!");
                }
                else
                {
                    Console.WriteLine("\nBrisanje otkazano.");
                }
            }
            else
            {
                Console.WriteLine("\nKorisnik nije pronađen!");
            }
            waitForAnyKey();
        }
        static void editUser()
        {
            printUsers();
            Console.Write("\nUnesite ID korisnika: ");
            var userId = getUserIdFromList();

            if (!confirmAction("Jeste li sigurni da želite urediti ovog korisnika?"))
            {
                Console.WriteLine("\nUređivanje otkazano.");
                waitForAnyKey();
                return;
            }

            var user = users[userId];
            var firstName = user.Item1;
            var lastName = user.Item2;
            var dateOfBirth = user.Item3;

            Console.Write($"\nUnesite novo ime (trenutno: {firstName}, Enter za preskok): ");
            var newFirstName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirstName))
                firstName = newFirstName;

            Console.Write($"Unesite novo prezime (trenutno: {lastName}, Enter za preskok): ");
            var newLastName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLastName))
                lastName = newLastName;

            Console.Write($"Unesite novi datum rođenja (trenutno: {dateOfBirth:yyyy-MM-dd}, Enter za preskok): ");
            string dateInput;
            do
            {
                dateInput = Console.ReadLine();
                if (DateTime.TryParse(dateInput, out DateTime newDateOfBirth))
                {
                    if (newDateOfBirth.Year <= 2025 && newDateOfBirth <= DateTime.Today)
                    {
                        dateOfBirth = newDateOfBirth;
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Neispravan datum! Unesi točan datum ili prekini unos s Enter-om.");
                }
            } while (!string.IsNullOrWhiteSpace(dateInput));

            users[userId] = new Tuple<string, string, DateTime, List<int>>(firstName, lastName, dateOfBirth, user.Item4);
            Console.WriteLine("\nKorisnik uspješno uređen!");
            waitForAnyKey();
        }
        static void printUsers()
        {
            Console.WriteLine();
            Console.WriteLine("ID - Ime i prezime:");
            foreach (var user in users.OrderBy(u => u.Key))
            {
                Console.WriteLine($"{user.Key} - {user.Value.Item1} {user.Value.Item2}");
            }
        }static void printUsersMenu()
        {
            Console.Clear();
            Console.WriteLine("PREGLED KORISNIKA");
            Console.WriteLine("1 - Svi korisnici (abecedno po prezimenu)");
            Console.WriteLine("2 - Korisnici stariji od 20 godina");
            Console.WriteLine("3 - Korisnici s barem 2 putovanja");
            Console.WriteLine("0 - Odustani");
            Console.Write("\nOdabir: ");

            var choice = validIntegerInput(0, 3);

            Console.Clear();
            switch (choice)
            {
                case 1:
                    printUsersSortedByLastName();
                    break;
                case 2:
                    printUsersOver20();
                    break;
                case 3:
                    printUsersWithMinTrips();
                    break;
                case 0:
                    return;
            }
            waitForAnyKey();
        }
        static void printUsersSortedByLastName()
        {
            var sortedUsers = users.OrderBy(u => u.Value.Item2).ThenBy(u => u.Value.Item1);
            Console.WriteLine("SVI KORISNICI:");
            foreach (var user in sortedUsers)
                Console.WriteLine($"{user.Key} - {user.Value.Item1} - {user.Value.Item2} - {user.Value.Item3}");
        }

        static void printUsersOver20()
        {
            var filteredUsers = users
                .Where(u => calculateAge(u.Value.Item3) > 20)
                .OrderBy(u => u.Key);
            
            Console.WriteLine("KORISNICI STARIJI OD 20 GODINA:");
            foreach (var user in filteredUsers)
            {
                var age = calculateAge(user.Value.Item3);
                Console.WriteLine($"{user.Key} - {user.Value.Item1} - {user.Value.Item2} - {user.Value.Item3} - {age} godina");
            }
        }

        static void printUsersWithMinTrips()
        {
            var filteredUsers = users
                .Where(u => u.Value.Item4.Count >= 2)
                .OrderBy(u => u.Key);
            
            Console.WriteLine("KORISNICI S BAREM 2 PUTOVANJA:");
            foreach (var user in filteredUsers)
                Console.WriteLine($"{user.Key} - {user.Value.Item1} - {user.Value.Item2} - {user.Value.Item3} - {user.Value.Item4.Count} putovanja");
        }
        static int calculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) 
                age--;
            return age;
        }
        
        static void tripsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("PUTOVANJA");
                Console.WriteLine("1 - Unos novog putovanja");
                Console.WriteLine("2 - Brisanje putovanja");
                Console.WriteLine("3 - Uređivanje postojećeg putovanja");
                Console.WriteLine("4 - Pregled svih putovanja");
                Console.WriteLine("5 - Izvještaji i analize");
                Console.WriteLine("0 - Povratak na glavni izbornik");
                Console.Write("\nOdabir: ");

                var choice = validIntegerInput(0, 5);

                switch (choice)
                {
                    case 1:
                        createTrip();
                        break;
                    case 2:
                        deleteTripMenu();
                        break;
                    case 3:
                        editTrip();
                        break;
                    case 4:
                        printTripsMenu();
                        break;
                    case 5:
                        reportsAndAnalysysMenu();
                        break;
                    case 0:
                        return;
                }
            }
        }

        static void createTrip()
        {
            Console.Clear();
            Console.WriteLine("UNOS NOVOG PUTOVANJA");
            printUsers();

            Console.Write("\nUnesite ID korisnika: ");
            var userId = getUserIdFromList();

            Console.Write("Unesite datum (YYYY-MM-DD): ");
            var tripDate = validDateInput();

            Console.Write("Unesite kilometražu: ");
            var kilometers = validDoubleInput();

            Console.Write("Unesite potrošeno gorivo (L): ");
            var fuelLiters = validDoubleInput();

            Console.Write("Unesite cijenu po litri: ");
            var pricePerLiter = validDoubleInput();

            addTrip(userId, tripDate, kilometers, fuelLiters, pricePerLiter);
            Console.WriteLine("\nPutovanje uspješno dodano!");
            waitForAnyKey();
        }
        static void deleteTripMenu()
        {
            Console.Clear();
            Console.WriteLine("BRISANJE PUTOVANJA");
            Console.WriteLine("1 - Po ID-u");
            Console.WriteLine("2 - Sva putovanja skuplja od iznosa");
            Console.WriteLine("3 - Sva putovanja jeftinija od iznosa");
            Console.WriteLine("0 - Odustani");
            Console.Write("\nOdabir: ");

            var choice = validIntegerInput(0, 3);

            switch (choice)
            {
                case 1:
                    deleteTripById();
                    break;
                case 2:
                    deleteTripsMoreExpensiveThan();
                    break;
                case 3:
                    deleteTripsLessExpensiveThan();
                    break;
            }
        }

        static void deleteTripById()
        {
            printTripsBasic();
            Console.Write("\nUnesite ID putovanja: ");
            var tripId = getTripIdFromList();

            if (confirmAction("Jeste li sigurni da želite izbrisati ovo putovanje?"))
            {
                var trip = trips[tripId];
                users[trip.Item1].Item4.Remove(tripId);
                trips.Remove(tripId);
                Console.WriteLine("\nPutovanje uspješno izbrisano!");
            }
            else
            {
                Console.WriteLine("\nBrisanje otkazano.");
            }
            waitForAnyKey();
        }

        static void deleteTripsMoreExpensiveThan()
        {
            printTripsBasic();
            Console.Write("\nUnesite iznos: ");
            var amount = validDoubleInput();

            var tripsToDelete = trips.Where(t => t.Value.Item6 > amount).ToList();
            
            if (tripsToDelete.Count == 0)
            {
                Console.WriteLine("\nNema putovanja skuplja od tog iznosa!");
                waitForAnyKey();
                return;
            }

            if (confirmAction($"Pronađeno je {tripsToDelete.Count} putovanja. Jeste li sigurni?"))
            {
                foreach (var trip in tripsToDelete)
                {
                    users[trip.Value.Item1].Item4.Remove(trip.Key);
                    trips.Remove(trip.Key);
                }
                Console.WriteLine($"\nIzbrisano {tripsToDelete.Count} putovanja!");
            }
            else
            {
                Console.WriteLine("\nBrisanje otkazano.");
            }
            waitForAnyKey();
        }

        static void deleteTripsLessExpensiveThan()
        {
            printTripsBasic();
            Console.Write("\nUnesite iznos: ");
            var amount = validDoubleInput();

            var tripsToDelete = trips.Where(t => t.Value.Item6 < amount).ToList();
            
            if (tripsToDelete.Count == 0)
            {
                Console.WriteLine("\nNema putovanja jeftinija od tog iznosa!");
                waitForAnyKey();
                return;
            }

            if (confirmAction($"Pronađeno je {tripsToDelete.Count} putovanja. Jeste li sigurni?"))
            {
                foreach (var trip in tripsToDelete)
                {
                    users[trip.Value.Item1].Item4.Remove(trip.Key);
                    trips.Remove(trip.Key);
                }
                Console.WriteLine($"\nIzbrisano {tripsToDelete.Count} putovanja!");
            }
            else
            {
                Console.WriteLine("\nBrisanje otkazano.");
            }
            waitForAnyKey();
        }
         static void editTrip()
        {
            printTripsBasic();
            Console.Write("\nUnesite ID putovanja: ");
            var tripId = getTripIdFromList();

            if (!confirmAction("Jeste li sigurni da želite urediti ovo putovanje?"))
            {
                Console.WriteLine("\nUređivanje otkazano.");
                waitForAnyKey();
                return;
            }

            var trip = trips[tripId];
            var userId = trip.Item1;
            var tripDate = trip.Item2;
            var kilometers = trip.Item3;
            var fuelLiters = trip.Item4;
            var pricePerLiter = trip.Item5;
            Console.WriteLine("\nU slučaju neispravnog unosa originalni podaci će ostati nepromjenjeni!\n");

            Console.Write($"\nUnesite novi datum (trenutno: {tripDate:yyyy-MM-dd}, Enter za preskok): ");
            var dateInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dateInput) && DateTime.TryParse(dateInput, out DateTime newDate))
                if (newDate.Year <= 2025 && newDate <= DateTime.Today)
                    tripDate = newDate;

            Console.Write($"Unesite novu kilometražu (trenutno: {kilometers}, Enter za preskok): ");
            var kmInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(kmInput) && double.TryParse(kmInput, out double newKm) && newKm > 0)
                kilometers = newKm;

            Console.Write($"Unesite novo gorivo (trenutno: {fuelLiters}, Enter za preskok): ");
            var fuelInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(fuelInput) && double.TryParse(fuelInput, out double newFuel) && newFuel > 0)
                fuelLiters = newFuel;

            Console.Write($"Unesite novu cijenu (trenutno: {pricePerLiter}, Enter za preskok): ");
            var priceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceInput) && double.TryParse(priceInput, out double newPrice) && newPrice > 0)
                pricePerLiter = newPrice;

            var totalCost = fuelLiters * pricePerLiter;
            trips[tripId] = new Tuple<int, DateTime, double, double, double, double>(userId, tripDate, kilometers, fuelLiters, pricePerLiter, totalCost);
            Console.WriteLine("\nPutovanje uspješno uređeno!");
            waitForAnyKey();
        }
        static void printTripsBasic()
        {
            Console.WriteLine();
            Console.WriteLine("ID - Datum, kilometraža, gorivo, cijena, trošak:");
            foreach (var trip in trips)
                Console.WriteLine($"{trip.Key} - {trip.Value.Item2:yyyy-MM-dd}, {trip.Value.Item3}km, {trip.Value.Item4:F2}L, {trip.Value.Item5:F2} EUR, {trip.Value.Item6:F2} EUR");
        }

        static void printTrip(KeyValuePair<int, Tuple<int, DateTime, double, double, double, double>> trip)
        {
            Console.WriteLine($"Putovanje #{trip.Key}\n" +
                              $"Datum: {trip.Value.Item2:yyyy-MM-dd}\n"+
                              $"Kilometri: {trip.Value.Item3}\n" +
                              $"Gorivo: {trip.Value.Item4} L\n" +
                              $"Cijena po litri: {trip.Value.Item5:F2} EUR\n" +
                              $"Trošak: {trip.Value.Item6:F2} EUR\n");
        }
        static void printTripsMenu()
        {
            Console.Clear();
            Console.WriteLine("PREGLED PUTOVANJA");
            Console.WriteLine("1 - Sva putovanja");
            Console.WriteLine("2 - Sortirana po trošku uzlazno");
            Console.WriteLine("3 - Sortirana po trošku silazno");
            Console.WriteLine("4 - Sortirana po kilometraži uzlazno");
            Console.WriteLine("5 - Sortirana po kilometraži silazno");
            Console.WriteLine("6 - Sortirana po datumu uzlazno");
            Console.WriteLine("7 - Sortirana po datumu silazno");
            Console.WriteLine("0 - Odustani");
            Console.Write("\nOdabir: ");

            var choice = validIntegerInput(0, 7);
            if (choice == 0) return;

            Console.Clear();

            var sortedTrips = trips.AsEnumerable();

            switch (choice)
            {
                case 2:
                    sortedTrips = sortedTrips.OrderBy(t => t.Value.Item6);
                    break;
                case 3:
                    sortedTrips = sortedTrips.OrderByDescending(t => t.Value.Item6);
                    break;
                case 4:
                    sortedTrips = sortedTrips.OrderBy(t => t.Value.Item3);
                    break;
                case 5:
                    sortedTrips = sortedTrips.OrderByDescending(t => t.Value.Item3);
                    break;
                case 6:
                    sortedTrips = sortedTrips.OrderBy(t => t.Value.Item2);
                    break;
                case 7:
                    sortedTrips = sortedTrips.OrderByDescending(t => t.Value.Item2);
                    break;
            }

            printTrips(sortedTrips);
            waitForAnyKey();

        }
        static void printTrips(IEnumerable<KeyValuePair<int, Tuple<int, DateTime, double, double, double, double>>> tripsToDisplay)
        {
            Console.WriteLine("PUTOVANJA:");
            Console.WriteLine(new string('-', 100));
            foreach (var trip in tripsToDisplay)
                printTrip(trip);
        }
        static void reportsAndAnalysysMenu()
        {
            printUsers();
            Console.Write("\nUnesite ID korisnika: ");
            var userId = getUserIdFromList();

            while (true)
            {
                Console.Clear();
                var user = users[userId];
                Console.WriteLine($"IZVJEŠTAJI - {user.Item1} {user.Item2}");
                Console.WriteLine("1 - Ukupna potrošnja goriva");
                Console.WriteLine("2 - Ukupni troškovi goriva");
                Console.WriteLine("3 - Prosječna potrošnja L/100km");
                Console.WriteLine("4 - Putovanje s najvećom potrošnjom");
                Console.WriteLine("5 - Pregled putovanja po datumu");
                Console.WriteLine("0 - Povratak");
                Console.Write("\nOdabir: ");

                var choice = validIntegerInput(0, 5);

                switch (choice)
                {
                    case 1:
                        showTotalFuelConsumption(userId);
                        break;
                    case 2:
                        showTotalCosts(userId);
                        break;
                    case 3:
                        showAverageConsumption(userId);
                        break;
                    case 4:
                        showMaxConsumptionTrip(userId);
                        break;
                    case 5:
                        showTripsByDate(userId);
                        break;
                    case 0:
                        return;
                }
            }
        }

        static void showTotalFuelConsumption(int userId)
        {
            var userTripIds = users[userId].Item4;
            var total = userTripIds.Sum(id => trips[id].Item4);
            Console.WriteLine($"\nUkupna potrošnja goriva: {total:F2} L");
            waitForAnyKey();
        }

        static void showTotalCosts(int userId)
        {
            var userTripIds = users[userId].Item4;
            var total = userTripIds.Sum(id => trips[id].Item6);
            Console.WriteLine($"\nUkupni troškovi: {total:F2} EUR");
            waitForAnyKey();
        }

        static void showAverageConsumption(int userId)
        {
            var userTripIds = users[userId].Item4;
            if (userTripIds.Count == 0)
            {
                Console.WriteLine("\nNema putovanja za ovog korisnika!");
                waitForAnyKey();
                return;
            }

            var totalFuel = userTripIds.Sum(id => trips[id].Item4);
            var totalKm = userTripIds.Sum(id => trips[id].Item3);
            
            if (totalKm > 0)
            {
                var average = (totalFuel / totalKm) * 100;
                Console.WriteLine($"\nProsječna potrošnja: {average:F2} L/100km");
            }
            else
            {
                Console.WriteLine("\nNema podataka o kilometraži!");
            }
            waitForAnyKey();
        }

        static void showMaxConsumptionTrip(int userId)
        {
            var userTripIds = users[userId].Item4;
            if (userTripIds.Count == 0)
            {
                Console.WriteLine("\nNema putovanja za ovog korisnika!");
                waitForAnyKey();
                return;
            }

            var maxFuel = userTripIds.Max(id => trips[id].Item4);
            var maxTripId = userTripIds.First(id => trips[id].Item4 == maxFuel);
            var maxTrip = trips[maxTripId];
            var maxTripPair = new KeyValuePair<int, Tuple<int,DateTime,double,double,double,double>>(maxTripId,maxTrip);

            Console.WriteLine("\nPutovanje s najvećom potrošnjom:");
            printTrip(maxTripPair);
            waitForAnyKey();
        }

        static void showTripsByDate(int userId)
        {
            Console.Write("\nUnesite datum (YYYY-MM-DD): ");
            var date = validDateInput();

            var userTripIds = users[userId].Item4;
            var tripsOnDate = userTripIds.Where(id => trips[id].Item2.Date == date.Date).ToList();
            
            if (tripsOnDate.Count == 0)
            {
                Console.WriteLine("\nNema putovanja na taj datum!");
            }
            else
            {
                Console.WriteLine($"\nPutovanja na datum {date:yyyy-MM-dd}:");
                Console.WriteLine(new string('-', 100));
                foreach (var tripId in tripsOnDate)
                {
                    var trip = trips[tripId];
                    var tripPair = new KeyValuePair<int, Tuple<int,DateTime,double,double,double,double>>(tripId,trip);
                    printTrip(tripPair);
                }
            }
            waitForAnyKey();
        }
    }
}
