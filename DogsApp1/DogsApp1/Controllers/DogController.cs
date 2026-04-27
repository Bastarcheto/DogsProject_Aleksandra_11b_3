using Microsoft.AspNetCore.Mvc;
using DogsApp1.Models.Dogs;
using DogsApp.Infrastructure.Data.Entities;
using DogApp.Core.Services;
using DogApp.Core.Contracts;

namespace DogsApp1.Controllers
{
    public class DogController : Controller
    {
        private readonly IDogService _dogService;

        public DogController(IDogService dogService)
        {
            this._dogService = dogService;
        }

        // GET: DogController
        public IActionResult Index(string searchStringBreed, string searchStringName)
        {
            var dogsFromDb = _dogService.GetDogs(searchStringBreed, searchStringName);

            List<DogAllViewModel> dogs = dogsFromDb.Select(d => new DogAllViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Age = d.Age,
                Breed = d.Breed,
                Picture = d.Picture
            }).ToList();

            return View(dogs);
        }

        // GET: DogController/Details/5
        public IActionResult Details(int id)
        {
            var item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }

            var dog = new DogCreateViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                Breed = item.Breed,
                Picture = item.Picture
            };

            return View(dog);
        }

        // GET: DogController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DogController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DogCreateViewModel bindingModel)
        {
            if (ModelState.IsValid)
            {
                var created = _dogService.Create(bindingModel.Name, bindingModel.Age, bindingModel.Breed, bindingModel.Picture);

                if (created)
                {
                    return RedirectToAction("Success");
                }
            }

            return View(bindingModel);
        }

        public IActionResult Success()
        {
            return View();
        }

        // GET: DogController/Edit/5
        public IActionResult Edit(int id)
        {
            var item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }

            var dog = new DogCreateViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                Breed = item.Breed,
                Picture = item.Picture
            };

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
                    bindingModel.Breed,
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
            var item = _dogService.GetDogById(id);
            if (item == null)
            {
                return NotFound();
            }

           DogCreateViewModel dog = new DogCreateViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                Breed = item.Breed,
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