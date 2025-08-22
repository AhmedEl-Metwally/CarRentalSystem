using CarRentalSystem.Exceptions;
using CarRentalSystem.GuardHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Models
{
    public class Car
    {
        public int Id { get; }
        public string Model { get; } = string.Empty;
        public decimal RentalPricePerDay { get; }
        public bool IsRented { get; private set; }
        public int SellerId { get; }

        public Car(int id, string model, decimal rentalPricePerDay, int sellerId)
        {
            Id = id;
            Model = model.Trim();
            RentalPricePerDay = rentalPricePerDay;
            IsRented = false;
            SellerId = sellerId;

            Guard.AgainstNonPositive(id, nameof(id));
            Guard.AgaistNullOrWhiteSpace(model,nameof(model), minLin: 2, maxLin: 100);
            Guard.AgainstNegative(rentalPricePerDay,nameof(rentalPricePerDay), allowZero: false);
            Guard.AgainstNonPositive(sellerId, nameof(sellerId));

        }

        public void MarkRented()
        {
            if (IsRented) throw new BusinessRuleException("Car already rented. ");
            IsRented = true;   
        }

    }
}
