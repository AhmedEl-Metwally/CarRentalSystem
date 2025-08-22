using CarRentalSystem.GuardHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Models
{
    public class RentalRecord
    {
        public int BuyerId { get;  }
        public int CarId { get;  }
        public int DaysRented { get;  }
        public decimal TotalCost { get;  }
        public DateTime CreatedAt { get;  }



        public RentalRecord(int buyerId, int carId, int daysRented, decimal totalCost, DateTime createdAt)
        {
            BuyerId = buyerId;
            CarId = carId;
            DaysRented = daysRented;
            TotalCost = totalCost;
            CreatedAt = DateTime.UtcNow;

            Guard.AgainstNonPositive(buyerId,nameof(buyerId));
            Guard.AgainstNonPositive(carId,nameof(carId));
            Guard.AgainstNonPositive(daysRented, nameof(daysRented));
            Guard.AgainstNegative(totalCost, nameof(totalCost), allowZero: false);

        }
    }
}
