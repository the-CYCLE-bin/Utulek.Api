using Utulek.Api.Entities;

namespace Utulek.Api.Repositories
{
    public interface IAnimalRepository
    {
        Task<List<Animal>> GetAllAsync();
        Task<Animal?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<Animal> AddAsync(Animal animal);
        Task<Animal?> UpdateAsync(int id, Animal animal);
    }
}
