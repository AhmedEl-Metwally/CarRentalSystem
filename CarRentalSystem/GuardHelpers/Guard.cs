using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.GuardHelpers
{
    public static class Guard
    {
        public static void AgaistNull(object? obj, string name)
        {
            if (obj is null) throw new ValidationException($"{name} cannot be null. " );
        }

        public static void AgaistNullOrWhiteSpace(string? text, string name, int minLin = 1, int maxLin = 200)
        {
            if(string.IsNullOrWhiteSpace(text))
                throw new ValidationException($"{name} cannot be null or whitespace. ");
            if(text.Length < minLin)
                throw new ValidationException($"{name} must be at least {minLin} characters. ");
            if(text.Length > maxLin)
                throw new ValidationException($"{name} must be at most {maxLin} characters. ");
        }

        public static void AgainstNegative(decimal amount, string name, bool allowZero = true)
        {
            if (allowZero)
            {
                if (amount < 0)
                    throw new ValidationException($"{name} cannot be negative. ");
                else
                    if(amount <=0)
                        throw new ValidationException($"{name} cannot be zero. ");
            }
        }

        public static void AgainstNonPositive(int number, string name)
        {
            if (number <= 0)
                throw new ValidationException($"{name} cannot be zero. ");
        }
    }
}
