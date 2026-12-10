using System.ComponentModel.DataAnnotations;

namespace Utulek.Api.Dtos
{
    public class CreateAnimalDto
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Species { get; set; } = string.Empty;

        [Required, Range(1, 500)]
        public int EstimatedAge { get; set; }

        [Required, StringLength(10), MinLength(10), MaxLength(10)]
        public string IntakeDate { get; set; } = string.Empty;
    }
}
