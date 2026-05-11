using DogsApp.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DogApp.Core.Contracts
{
    public interface IDogService
    {
        bool Create(string name, int age, int breedId, string picture, string userId);
        bool Update(int dogId, string name, int age, int breedId, string picture);
        List<Dogo> GetDogs();
        Dogo GetDogById(int dogId);
        bool RemoveById(int dogId);
        List<Dogo> GetDogs(string searchStringBreed, string searchStringName);

        
    }
}
