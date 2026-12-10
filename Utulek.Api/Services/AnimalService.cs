using Utulek.Api.Dtos;
using Utulek.Api.Entities;
using Utulek.Api.Repositories;

namespace Utulek.Api.Services
{
    public class AnimalService
    {
        private readonly IAnimalRepository _repository;

        public AnimalService(IAnimalRepository repository)
        {
            _repository = repository;
            Console.WriteLine("AnimalService created");
        }

        public async Task<List<Animal>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Animal?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return await _repository.DeleteAsync(id);
        }

        public async Task<Animal> CreateAsync(CreateAnimalDto dto)
        {
            if (!dto.IntakeDate.Contains("-"))
            {
                throw new ArgumentException("Datumovy format musi obsahovat -");
            }

            Animal animal = new Animal
            {
                Name = dto.Name,
                Species = dto.Species,
                EstimatedAge = dto.EstimatedAge,
                IntakeDate = dto.IntakeDate
            };

            return await _repository.AddAsync(animal);
        }

        public async Task<Animal?> UpdateAsync(int id, UpdateAnimalDto dto)
        {
            if (!dto.IntakeDate.Contains("-"))
            {
                throw new ArgumentException("Datumovy format musi obsahovat -");
            }

            Animal animal = new Animal
            {
                Name = dto.Name,
                Species = dto.Species,
                EstimatedAge = dto.EstimatedAge,
                IntakeDate = dto.IntakeDate
            };

            return await _repository.UpdateAsync(id, animal);
        }
    }
}
