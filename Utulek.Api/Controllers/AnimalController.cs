using Microsoft.AspNetCore.Mvc;
using Utulek.Api.Dtos;
using Utulek.Api.Entities;
using Utulek.Api.Services;

namespace Utulek.Api.Controllers
{
    [ApiController]
    [Route("api/animals")]
    public class AnimalController : ControllerBase
    {
        private readonly AnimalService _service;

        public AnimalController(AnimalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Animal>>> GetAll()
        {
            List<Animal> animals = await _service.GetAllAsync();
            return Ok(animals);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> GetById(int id)
        {
            Animal? animal = await _service.GetByIdAsync(id);

            if (animal is null)
            {
                return NotFound();
            }

            return Ok(animal);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent(); // povedlo se (204)
        }

        [HttpPost]
        public async Task<ActionResult<Animal>> Create(CreateAnimalDto dto)
        {
            try
            {
                Animal created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        [HttpPut("id")]
        public async Task<ActionResult<Animal>> Update(int id, UpdateAnimalDto dto)
        {
            try
            {
                Animal? updated = await _service.UpdateAsync(id, dto);

                if (updated is null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
