using Utulek.Api.Entities;

namespace Utulek.Api.Repositories
{
    public class InMemoryAnimalRepository : IAnimalRepository
    {
        private readonly List<Animal> _animals = new List<Animal>
        {
            new Animal { Id = 1, Name = "Micka", Species = "cat", EstimatedAge = 1, IntakeDate = "2026/09/01" },
            new Animal { Id = 2, Name = "Rex", Species = "dog", EstimatedAge = 3, IntakeDate = "2026/10/14" },
            new Animal { Id = 3, Name = "Kocour", Species = "cat", EstimatedAge = 2, IntakeDate = "2026/11/03" }
        };

        public Task<List<Animal>> GetAllAsync()
        {
            return Task.FromResult(_animals);
        }

        public Task<Animal?> GetByIdAsync(int id)
        {
            Console.WriteLine("ok the id for that fuckin animal should be " + id);
            foreach (Animal animal in _animals)
            {
                if (animal.Id == id)
                {
                    Console.WriteLine("found that fuckin animal");
                    return Task.FromResult(animal);
                }
            }

            Console.WriteLine("found no fuckin animal");
            return null;
        }

        public Task<bool> DeleteAsync(int id)
        {
            Animal? found = null;

            foreach (Animal animal in _animals)
            {
                if (animal.Id == id)
                {
                    found = animal;
                    break;
                }
            }

            if (found is null)
            {
                return Task.FromResult(false);
            }

            _animals.Remove(found);

            return Task.FromResult(true);
        }

        public Task<Animal> AddAsync(Animal animal)
        {
            int maxId = 0;

            foreach (Animal _animal in _animals)
            {
                if (_animal.Id > maxId)
                {
                    maxId = _animal.Id;
                }
            }

            animal.Id = maxId + 1;
            _animals.Add(animal);

            return Task.FromResult(animal);
        }

        public Task<Animal?> UpdateAsync(int id, Animal animal)
        {
            Animal? existing = null;

            foreach (Animal _animal in _animals)
            {
                if (_animal.Id == id)
                {
                    existing = _animal;
                    break;
                }
            }

            if (existing is null)
            {
                return Task.FromResult<Animal?>(null);
            }

            existing.Name = animal.Name;
            existing.Species = animal.Species;
            existing.EstimatedAge = animal.EstimatedAge;
            existing.IntakeDate = animal.IntakeDate;

            return Task.FromResult<Animal?>(existing);
        }

        public InMemoryAnimalRepository()
        {
            Console.WriteLine("InMemoryAnimalRepository created");
        }
    }
}
