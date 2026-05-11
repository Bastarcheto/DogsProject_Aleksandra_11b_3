using DogsApp1.Models.Breed;
using System.ComponentModel.DataAnnotations;

namespace DogsApp1.Models.Dogs
{
    public class DogCreateViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Display(Name = "Name")]
        public string Name { get; set; } = null!;

        [Range(0, 30, ErrorMessage = "Age must be between 0 and 30")]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required]
        [Display(Name = "Breed")]
       
        public int BreedId { get; set; }

        [Display(Name = "Doge Picture")]
        public string? Picture { get; set; }

        public virtual List<BreedPairViewModel> Breeds { get; set; } = new List<BreedPairViewModel>();

        public int OwnerId { get; set; }

    }
}
