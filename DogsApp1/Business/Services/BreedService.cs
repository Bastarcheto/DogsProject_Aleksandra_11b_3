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
    public class BreedService : IBreedService
    {
        private readonly ApplicationDbContext _context;

        public BreedService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Breed GetBreedById(int breedId)
        {
            return _context.Breeds.Find(breedId);
        }
        public List<Breed> GetBreeds()
        {
            return _context.Breeds.ToList();
        }
        public List<Dogo> GetDogsByBreed(int breedId)
        {
           return _context.Dog.Where(d => d.BreedId == breedId).ToList();
        }
        
           
        
    }
}
