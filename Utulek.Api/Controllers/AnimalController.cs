using Microsoft.AspNetCore.Mvc;
using Utulek.Api.Entities;

namespace Utulek.Api.Controllers
{
    [ApiController]
    [Route("api/animals")]
    public class AnimalController : ControllerBase
    {
        private static readonly List<Animal> _animals = new List<Animal>
        {
            new Animal { Id = 1, Name = "Micka", Species = "cat", EstimatedAge = 1, IntakeDate = "2026/09/01" },
            new Animal { Id = 2, Name = "Rex", Species = "dog", EstimatedAge = 3, IntakeDate = "2026/10/14" },
            new Animal { Id = 3, Name = "Kocour", Species = "cat", EstimatedAge = 2, IntakeDate = "2026/11/03" }
        };

        [HttpGet]
        public async Task<ActionResult<List<Animal>>> GetAll()
        {
            List<Animal> animals = _animals;
            return Ok(_animals);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> GetById(int id)
        {
            foreach (Animal animal in _animals)
            {
                if (animal.Id == id)
                {
                    return Ok(animal);
                }
            }

            return NotFound();
        }
    }
}
