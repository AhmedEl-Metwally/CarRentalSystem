using CarRentalSystem.Exceptions;
using CarRentalSystem.GenericRepository;
using CarRentalSystem.GuardHelpers;
using CarRentalSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Services
{
    public sealed class CarService
    {
        private readonly Repository<Car> _car;
        private readonly Repository<RentalRecord> _rentalRecord;
        private readonly Repository<Users> _users;

        public CarService(Repository<Car> car, Repository<RentalRecord> rentalRecord, Repository<Users> users)
        {
            _car = car ?? throw new ArgumentNullException(nameof(car));
            _rentalRecord = rentalRecord ?? throw new ArgumentNullException(nameof(rentalRecord)) ;
            _users = users ?? throw new ArgumentNullException(nameof(users)) ;
        }

        public Car AddCar(Users seller, int carId, string model, decimal pricePerDay)
        {
            Guard.AgaistNull(seller,nameof(seller));
            if (seller.UserRole != Role.Seller)
                throw new BusinessRuleException("Only sellers can add cars.");

            var car = new Car(carId,model,pricePerDay,seller.Id);
            _car.EnsureIdUniqueIfExists(car);
            _car.Add(car);
            return car;
        }

        public IReadOnlyList<Car> GetAvailableCars()
        {
            var list = _car.GetMany(c=> !c.IsRented);
            return list;
        }

        public IReadOnlyList<Car> GetSellerCars(Users seller)
        {
            Guard.AgaistNull(seller, nameof(seller));
            return _car.GetMany(c=>c.SellerId == seller.Id);
        }

        public IReadOnlyList<RentalRecord> GetBuyerHistory(Users buyer)
        {
            Guard.AgaistNull(buyer,nameof(buyer));
            return _rentalRecord.GetMany(c=>c.BuyerId == buyer.Id);
        }

        public RentalRecord RentCar(Users buyer, int carId, int days)
        {
            Guard.AgaistNull(buyer, nameof(buyer));
            if(buyer.UserRole != Role.Buyer)
                throw new BusinessRuleException("Only buyers can rent cars.");

            Guard.AgainstNonPositive(days,nameof(days));

            var car = _car.GetOrTrow(c=>c.Id == carId, $"Car with Id {carId} not found.");
            if(car.IsRented)
                throw new BusinessRuleException("Car is already rented.");

            var totalCost = car.RentalPricePerDay*days;
            if(totalCost <= 0m)
                throw new BusinessRuleException("Calculated total cost must be > 0.");

            buyer.Debit(totalCost);
            var saller = _users.GetOrTrow(u=>u.Id == car.SellerId, $"Seller with Id {car.SellerId} not found.");
            saller.Credit(totalCost);

            car.MarkRented();
            var record = new RentalRecord(buyer.Id,carId,days,totalCost,DateTime.UtcNow);
            _rentalRecord.Add(record);
            return record;
        }

    }
}
