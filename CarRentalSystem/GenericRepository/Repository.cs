using CarRentalSystem.Exceptions;
using CarRentalSystem.GuardHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.GenericRepository
{
    public class Repository<T>
    {
        private readonly List<T> _items = new ();

        public void Add(T item)
        {
            Guard.AgaistNull(item,nameof(item));
            _items.Add(item);
        }

        public IReadOnlyList<T> GetAll => _items;

        public T? Get(Predicate<T> predicate)
        {
            Guard.AgaistNull(predicate,nameof(predicate));
            return _items.Find(predicate);
        }

        public List<T> GetMany(Predicate<T> predicate)
        {
            Guard.AgaistNull(predicate,nameof(predicate));
            return _items.FindAll(predicate);   
        }

        public T GetOrTrow(Predicate<T> predicate , string notFoundMessage)
        {
            var item = Get(predicate);
            if(item is null) throw new NotFoundException(notFoundMessage);
            return item;
        }

        public void EnsureIdUniqueIfExists(object entity)
        {
            var idProp = typeof(T).GetProperty("Id");
            if (idProp is null) return;

            var newId = idProp.GetValue(entity);
            if(_items.Any(x => Equals(idProp.GetValue(x), newId)))
                throw new ValidationException($"{typeof(T).Name} with Id '{newId}' already exists.");
        }
    }
}
