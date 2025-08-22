using CarRentalSystem.GenericRepository;
using CarRentalSystem.Models;
using CarRentalSystem.Services;


namespace CarRentalSystem.TestScenario
{
    public static class Demo
    {
        public static void Run()
        {
            var userRep = new Repository<Users>();
            var carRep = new Repository<Car>();
            var rentalRep = new Repository<RentalRecord>();

            var usersService = new UsersService(userRep);
            var carService = new CarService(carRep,rentalRep,userRep);

            int userId = 1;
            int carId = 1;

            Console.WriteLine("=== Car Rental System (Validated) — Demo ===\n");

            try 
            {
                var seller = usersService.Register(userId++, "Alice", Role.Seller);
                var buyer = usersService.Register(userId++, "Bob", Role.Buyer);

                var car = carService.AddCar(seller, carId++, "Toyota Corolla", 120m);
                Console.WriteLine($"[OK] Car added: #{car.Id} {car.Model} @ {car.RentalPricePerDay:C} (Seller {seller.Name})");

                usersService.AddMoney(buyer, 500m);
                Console.WriteLine($"[OK] {buyer.Name} balance: {usersService.GetBalance(buyer):C}");

                var available = carService.GetAvailableCars();
                Console.WriteLine("\nAvailable cars:");
                foreach (var c in available)
                    Console.WriteLine($"- #{c.Id} {c.Model} @ {c.RentalPricePerDay:C} | Rented? {c.IsRented}");

                var record = carService.RentCar(buyer, car.Id, days: 3);
                Console.WriteLine($"\n[OK] Rental done: Buyer={buyer.Name}, Car={car.Model}, Days={record.DaysRented}, Total={record.TotalCost:C}");

                Console.WriteLine($"\nBalances after rental:");
                Console.WriteLine($"- {buyer.Name}:  {buyer.Balance:C}");
                Console.WriteLine($"- {seller.Name}: {seller.Balance:C}");

                var history = carService.GetBuyerHistory(buyer);
                Console.WriteLine("\nBuyer rental history:");
                foreach (var r in history)
                    Console.WriteLine($"- CarId={r.CarId}, Days={r.DaysRented}, Total={r.TotalCost:C}, At={r.CreatedAt:u}");

                var sellerCars = carService.GetSellerCars(seller);
                Console.WriteLine("\nSeller cars:");
                foreach (var sc in sellerCars)
                    Console.WriteLine($"- #{sc.Id} {sc.Model}, Price/day={sc.RentalPricePerDay:C}, Rented={sc.IsRented}");

                Console.WriteLine("\n[TEST] Try renting the same car again:");
                Try(() => carService.RentCar(buyer, car.Id, 1));

                Console.WriteLine("\n[TEST] Try renting non-existing car (Id=999):");
                Try(() => carService.RentCar(buyer, 999, 2));

                Console.WriteLine("\n[TEST] Seller tries to add invalid car price (<=0):");
                Try(() => carService.AddCar(seller, carId++, "Honda Civic", 0m));

                Console.WriteLine("\n[TEST] Buyer tries to rent more than available funds:");
                var newCar = carService.AddCar(seller, carId++, "BMW 320i", 400m);
                Try(() => carService.RentCar(buyer, newCar.Id, 5)); 

                Console.WriteLine("\n=== Demo Completed ===");

            }
            catch (Exception ex) 
            {
                Console.WriteLine($"\n[UNHANDLED ERROR] {ex.GetType().Name}: {ex.Message}");
            }

        }

        private static void Try(Action action)
        {
            try
            {
                action();
                Console.WriteLine("[Unexpected] Operation should have failed but succeeded.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Expected Error] {ex.GetType().Name}: {ex.Message}");
            }
        }

    }
}
