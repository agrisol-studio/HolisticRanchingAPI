using HolisticRanching.Models;

namespace HolisticRanching.Services;

public interface IAnimalService
{
    Task<Animal> CreateAnimalAsync(Animal animal);
    Task<Animal?> GetAnimalByIdAsync(string id);
    Task<(List<Animal> Items, int Total)> GetAnimalsAsync(
        string? tagNumber = null,
        string? sex = null,
        string? status = null,
        string? breed = null,
        DateTime? updatedSince = null,
        int page = 1,
        int pageSize = 50);
    Task<Animal> UpdateAnimalAsync(string id, Animal animal);
    Task<bool> DeleteAnimalAsync(string id);
}
