using Microsoft.AspNetCore.Mvc;
using DogsApp1.Models.Dogs;
using DogsApp.Infrastructure.Data.Entities;
using DogApp.Core.Services;
using DogApp.Core.Contracts;
using DogsApp1.Models.Breed;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace DogsApp1.Controllers
{
    [Authorize]
    public class DogController : Controller
    {
        private readonly IDogService _dogService;
        private readonly IBreedService _breedService;

        public DogController(IDogService dogService, IBreedService breedService)
        {
            this._dogService = dogService;
            this._breedService = breedService;
        }

        // GET: DogController
        [AllowAnonymous]
        public IActionResult Index(string searchStringBreed, string searchStringName)
        {
           List<DogAllViewModel> dogs = _dogService.GetDogs(searchStringBreed, searchStringName)
                .Select(item => new DogAllViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Age = item.Age,
                    BreedName = item.Breed.Name,
                    Picture = item.Picture,
                    FullName = item.Owner.FirstName + " " + item.Owner.LastName
                }).ToList();

            return View(dogs);
        }

        // GET: DogController/Details/5
        public IActionResult Details(int id)
        {
            Dogo item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }
            DogAllViewModel dog = new DogAllViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.Picture,
                FullName = item.Owner.FirstName + " " + item.Owner.LastName
            };

            return View(dog);
        }

        // GET: DogController/Create
        public IActionResult Create()
        {
            var dog = new DogCreateViewModel();
            dog.Breeds = _breedService.GetBreeds()
                .Select(c => new BreedPairViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList();
            return View(dog);
        }

        // POST: DogController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] DogCreateViewModel dog)
        {
            if (ModelState.IsValid)
            {
                string currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var createdId = _dogService.Create(dog.Name, dog.Age, dog.BreedId, dog.Picture, currentUserId);

                if (createdId)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View();
        }

        public IActionResult Success()
        {
            return View();
        }

        // GET: DogController/Edit/5
        public IActionResult Edit(int id)
        {
            Dogo item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }
            DogCreateViewModel dog = new DogCreateViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedId = item.BreedId,
                Picture = item.Picture
            };
            dog.Breeds = _breedService.GetBreeds()
                .Select(c => new BreedPairViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList();
            return View(dog);
        }

        // POST: DogController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DogCreateViewModel bindingModel)
        {
            if (ModelState.IsValid)
            {
                var updated = _dogService.Update(
                    id,
                    bindingModel.Name,
                    bindingModel.Age,
                    bindingModel.BreedId,
                    bindingModel.Picture);
                    
                if (updated)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(bindingModel);
        }

        // GET: DogController/Delete/5
        public IActionResult Delete(int id)
        {
            Dogo item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }

           DogAllViewModel dog = new DogAllViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.Picture
            };

            return View(dog);
        }

        // POST: DogController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            var deleted = _dogService.RemoveById(id);

            if (deleted)
            {
                return RedirectToAction("Index", "Dog");
            }
            else
            {
                return View();
            }
                
        }
    }
}