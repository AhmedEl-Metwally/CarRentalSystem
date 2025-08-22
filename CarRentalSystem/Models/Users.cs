using CarRentalSystem.Exceptions;
using CarRentalSystem.GuardHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public Role UserRole { get; set; }

        public Users(int id, string name,  Role role)
        {
            Id = id;
            Name = name.Trim();
            Balance = 0m;
            UserRole = role;

            Guard.AgainstNegative(id,nameof(id));
            Guard.AgaistNullOrWhiteSpace(name, nameof(name), minLin: 2, maxLin: 80);
        }

        public void Credit(decimal amount)
        {
            Guard.AgainstNegative(amount,nameof(amount), allowZero: false);
            Balance += amount;
        }

        public void Debit(decimal amount)
        {
            Guard.AgainstNegative(amount, nameof(amount), allowZero: false);
            if (amount > Balance)
                throw new BusinessRuleException($"Insufficient balance. Needed {amount:C}, available {Balance:C}.");
            Balance -= amount;
        }

    }
}
