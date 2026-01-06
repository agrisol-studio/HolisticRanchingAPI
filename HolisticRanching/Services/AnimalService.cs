using HolisticRanching.Models;

namespace HolisticRanching.Services;

public class AnimalService : IAnimalService
{
    private readonly List<Animal> _animals = new();
    private readonly object _lock = new();

    public Task<Animal> CreateAnimalAsync(Animal animal)
    {
        lock (_lock)
        {
            animal.Id = Guid.NewGuid().ToString();
            animal.CreatedAt = DateTime.UtcNow;
            animal.UpdatedAt = DateTime.UtcNow;
            
            if (animal.BirthDate.HasValue)
            {
                animal.Age = CalculateAge(animal.BirthDate.Value);
            }
            
            _animals.Add(animal);
            return Task.FromResult(animal);
        }
    }

    public Task<Animal?> GetAnimalByIdAsync(string id)
    {
        lock (_lock)
        {
            var animal = _animals.FirstOrDefault(a => a.Id == id);
            return Task.FromResult(animal);
        }
    }

    public Task<(List<Animal> Items, int Total)> GetAnimalsAsync(
        string? tagNumber = null,
        string? sex = null,
        string? status = null,
        string? breed = null,
        DateTime? updatedSince = null,
        int page = 1,
        int pageSize = 50)
    {
        lock (_lock)
        {
            var query = _animals.AsEnumerable();

            if (!string.IsNullOrEmpty(tagNumber))
            {
                query = query.Where(a => a.TagNumber.Contains(tagNumber, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(sex))
            {
                query = query.Where(a => a.Sex.Equals(sex, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(breed))
            {
                query = query.Where(a => a.BreedMix != null && 
                    a.BreedMix.Contains(breed, StringComparison.OrdinalIgnoreCase));
            }

            if (updatedSince.HasValue)
            {
                query = query.Where(a => a.UpdatedAt >= updatedSince.Value);
            }

            var total = query.Count();
            var items = query
                .OrderByDescending(a => a.UpdatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult((items, total));
        }
    }

    public Task<Animal> UpdateAnimalAsync(string id, Animal animal)
    {
        lock (_lock)
        {
            var existing = _animals.FirstOrDefault(a => a.Id == id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Animal with id {id} not found");
            }

            animal.Id = id;
            animal.CreatedAt = existing.CreatedAt;
            animal.UpdatedAt = DateTime.UtcNow;
            
            if (animal.BirthDate.HasValue)
            {
                animal.Age = CalculateAge(animal.BirthDate.Value);
            }

            _animals.Remove(existing);
            _animals.Add(animal);
            
            return Task.FromResult(animal);
        }
    }

    public Task<bool> DeleteAnimalAsync(string id)
    {
        lock (_lock)
        {
            var animal = _animals.FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                return Task.FromResult(false);
            }

            _animals.Remove(animal);
            return Task.FromResult(true);
        }
    }

    private AnimalAge CalculateAge(DateTime birthDate)
    {
        var now = DateTime.UtcNow;
        var years = now.Year - birthDate.Year;
        var months = now.Month - birthDate.Month;

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return new AnimalAge { Years = years, Months = months };
    }
}
