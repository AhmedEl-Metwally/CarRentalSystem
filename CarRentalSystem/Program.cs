using CarRentalSystem.GenericRepository;
using CarRentalSystem.Models;
using CarRentalSystem.Services;
using CarRentalSystem.TestScenario;

namespace CarRentalSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Demo.Run();

            Console.WriteLine("=== Car Rental System === ");
            Console.WriteLine(" 1 - Demo Data (preloaded) ");
            Console.WriteLine(" 2 - Semi-Interactive (choose from options) ");
            Console.WriteLine(" 3 - Full User Input ");

            Console.Write("Select an option (1-3): ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                //Demo Data
                Console.WriteLine("\n--- Running Demo ---\n");
                Demo.Run();
            }
            else if (choice == "2")
            {
                //Semi-Interactive
                Console.WriteLine("\n--- Running Semi-Interactive Mode ---\n");

                var userRepo = new Repository<Users>();
                var carRepo = new Repository<Car>();
                var rentalRepo = new Repository<RentalRecord>();

                var usersService = new UsersService(userRepo);
                var carService = new CarService(carRepo, rentalRepo, userRepo);

                var saller = usersService.Register(1, "Ahmed", Role.Seller);
                var buyer = usersService.Register(2, "Mohamed", Role.Buyer);
                usersService.AddMoney(buyer, 1000m);

                carService.AddCar(saller, 1, "Audi", 600m);
                carService.AddCar(saller, 2, "BMW", 400m);
                carService.AddCar(saller, 3, "Porsche", 200m);

                Console.WriteLine("Available cars: ");
                foreach (var item in carService.GetAvailableCars())
                    Console.WriteLine($"Car ID: {item.Id}, Model: {item.Model}, Price/Day: {item.RentalPricePerDay}/*, IsRented: {item.IsRented}*/");

                Console.WriteLine("\nEnter Car Id to rent: ");
                if (!int.TryParse(Console.ReadLine(), out int carId))
                {
                    Console.WriteLine("Invalid Car Id. Exiting... ");
                    return;
                }

                Console.WriteLine("Enter rental days: ");
                if (!int.TryParse(Console.ReadLine(), out int day))
                {
                    Console.WriteLine("Invalid days. Exiting... ");
                    return;
                }

                try
                {
                    var record = carService.RentCar(buyer, carId, day);
                    Console.WriteLine($"\n[OK] Rental done: Buyer={buyer.Name}, CarId={record.CarId}, Days={record.DaysRented}, Total={record.TotalCost:C}");
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else if (choice == "3")
            {
                //Full User Input
                Console.WriteLine("\n--- Running Full User Input Mode ---\n");

                var userRepo = new Repository<Users>();
                var carRepo = new Repository<Car>();
                var rentalRepo = new Repository<RentalRecord>();

                var usersService = new UsersService(userRepo);
                var usersCar = new CarService(carRepo, rentalRepo, userRepo);

                Console.WriteLine("Register as Seller: ");
                var sellerName = Console.ReadLine();
                var seller = usersService.Register(1,sellerName,Role.Seller);

                Console.WriteLine("Register as Buyer: ");
                var buyerName = Console.ReadLine();
                var buyer = usersService.Register(2, buyerName, Role.Buyer);

                Console.WriteLine("Enter Buyer Initial Balance: ");
                decimal balance = decimal.Parse(Console.ReadLine() ?? "0");
                usersService.AddMoney(buyer, balance);

                Console.WriteLine("Enter Car Model: ");
                var carModel = Console.ReadLine();

                Console.WriteLine("Enter Price Per Day: ");
                decimal pricePerDay = decimal.Parse(Console.ReadLine() ?? "0");
                var car = usersCar.AddCar(seller,1, carModel, pricePerDay);

                Console.WriteLine("Enter Rental Days: ");
                int days = int.Parse(Console.ReadLine() ?? "0");

                try
                {
                    var record = usersCar.RentCar(buyer,car.Id,days);
                    Console.WriteLine($"\n[OK] Rental done: Buyer={buyer.Name}, CarId={record.CarId}, Days={record.DaysRented}, Total={record.TotalCost:C}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
                Console.WriteLine("Invalid choice. Exiting...");
        }
    }
}
