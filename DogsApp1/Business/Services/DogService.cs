using DogApp.Core.Contracts;
using DogsApp.Infrastructure.Data.Entities;
using DogsApp1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DogApp.Core.Services
{
    public class DogService : IDogService
    {
        private readonly ApplicationDbContext _context;

        public DogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool Create(string name, int age, int breedId, string? picture, string userId)
        {
            Dogo dog = new Dogo()

            {
                Name = name,
                Age = age,
                Breed = _context.Breeds.Find(breedId),
                Picture = picture,
                OwnerId = userId
            }; 
            _context.Dog.Add(dog);
            return _context.SaveChanges() != 0;
        }

        public Dogo GetDogById(int dogId)
        {
            return _context.Dog.Find(dogId);
        }

        public List<Dogo> GetDogos(string searchStringBreed, string searchStringName)
        {
            throw new NotImplementedException();
        }

        public List<Dogo> GetDogs()
        {
            List<Dogo> dogs = _context.Dog.ToList();
            return dogs;
        }

        public List<Dogo> GetDogs(string searchStringBreed, string searchStringName)
        {
            List<Dogo> dogs = _context.Dog.ToList();

            if (!String.IsNullOrEmpty(searchStringBreed) && !String.IsNullOrEmpty(searchStringName))
            {
                dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed) && d.Name.Contains(searchStringName)).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringBreed))
            {
                dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed)).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringName))
            {
                dogs = dogs.Where(d => d.Name.Contains(searchStringName)).ToList();
            }

            return dogs;
        }
        public bool RemoveById(int dogId)
        {
            var dog = GetDogById(dogId);

            if (dog == default(Dogo))
            {
                return false;
            }

            _context.Remove(dog);
            return _context.SaveChanges() != 0;
        }

        public bool Update(int dogId, string name, int age, int breedId, string? picture)
        {
            var dog = GetDogById(dogId);
            if (dog == default(Dogo))
            {
                return false;
            }
            dog.Name = name;
            dog.Age = age;
            dog.Breed = _context.Breeds.Find(breedId);
            dog.Picture = picture;
            _context.Update(dog);
            return _context.SaveChanges() != 0;
        }
    }   
}
