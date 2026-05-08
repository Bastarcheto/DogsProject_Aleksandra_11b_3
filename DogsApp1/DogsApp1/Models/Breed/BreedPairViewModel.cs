using System.ComponentModel.DataAnnotations;

namespace DogsApp1.Models.Breed
{
    public class BreedPairViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Breed Name")]
        public string Name { get; set; } = null!;


    }
}
