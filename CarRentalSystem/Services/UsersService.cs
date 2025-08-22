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
    public sealed class UsersService
    {
        private readonly Repository<Users> _users;

        public UsersService(Repository<Users> users)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
        }

        public Users Register(int id, string name, Role role)
        {
            var user = new Users(id,name,role);
            _users.EnsureIdUniqueIfExists(user);
            _users.Add(user);
            return user;
        }

        public void AddMoney(Users users, decimal amount)
        {
            Guard.AgaistNull(users,nameof(users));
            users.Credit(amount);
        }

        public decimal GetBalance(Users users)
        {
            Guard.AgaistNull(users,nameof(users));
            return users.Balance;
        }

        public Users GetIdOrThrow(int id) =>
            _users.GetOrTrow(t=>t.Id == id, $"User with Id {id}  was not found. ");

    }








}
