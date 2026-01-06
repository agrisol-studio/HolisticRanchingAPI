using HolisticRanching.Models;

namespace HolisticRanching.Services;

public class MatingSeasonService : IMatingSeasonService
{
    private readonly List<MatingSeason> _seasons = new();
    private readonly List<AnimalInSeason> _animalsInSeasons = new();
    private readonly object _lock = new();

    public Task<MatingSeason> CreateMatingSeasonAsync(MatingSeason season)
    {
        lock (_lock)
        {
            season.Id = Guid.NewGuid().ToString();
            season.CreatedAt = DateTime.UtcNow;
            season.UpdatedAt = DateTime.UtcNow;
            _seasons.Add(season);
            return Task.FromResult(season);
        }
    }

    public Task<MatingSeason?> GetMatingSeasonByIdAsync(string id)
    {
        lock (_lock)
        {
            var season = _seasons.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(season);
        }
    }

    public Task<List<MatingSeason>> GetMatingSeasonsAsync(int? year = null)
    {
        lock (_lock)
        {
            var query = _seasons.AsEnumerable();
            
            if (year.HasValue)
            {
                query = query.Where(s => s.Year == year.Value);
            }

            var seasons = query.OrderByDescending(s => s.StartDate).ToList();
            return Task.FromResult(seasons);
        }
    }

    public Task<MatingSeason> UpdateMatingSeasonAsync(string id, MatingSeason season)
    {
        lock (_lock)
        {
            var existing = _seasons.FirstOrDefault(s => s.Id == id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Mating season with id {id} not found");
            }

            season.Id = id;
            season.CreatedAt = existing.CreatedAt;
            season.UpdatedAt = DateTime.UtcNow;

            _seasons.Remove(existing);
            _seasons.Add(season);
            
            return Task.FromResult(season);
        }
    }

    public Task<bool> DeleteMatingSeasonAsync(string id)
    {
        lock (_lock)
        {
            var season = _seasons.FirstOrDefault(s => s.Id == id);
            if (season == null)
            {
                return Task.FromResult(false);
            }

            _seasons.Remove(season);
            _animalsInSeasons.RemoveAll(a => a.SeasonId == id);
            return Task.FromResult(true);
        }
    }

    public Task<AnimalInSeason> AddAnimalToSeasonAsync(string seasonId, AnimalInSeason animalInSeason)
    {
        lock (_lock)
        {
            var season = _seasons.FirstOrDefault(s => s.Id == seasonId);
            if (season == null)
            {
                throw new KeyNotFoundException($"Mating season with id {seasonId} not found");
            }

            animalInSeason.Id = Guid.NewGuid().ToString();
            animalInSeason.SeasonId = seasonId;
            animalInSeason.CreatedAt = DateTime.UtcNow;
            animalInSeason.UpdatedAt = DateTime.UtcNow;
            
            _animalsInSeasons.Add(animalInSeason);
            return Task.FromResult(animalInSeason);
        }
    }

    public Task<List<AnimalInSeason>> GetAnimalsInSeasonAsync(string seasonId)
    {
        lock (_lock)
        {
            var animals = _animalsInSeasons
                .Where(a => a.SeasonId == seasonId)
                .OrderBy(a => a.CreatedAt)
                .ToList();
            return Task.FromResult(animals);
        }
    }

    public Task<AnimalInSeason> UpdateAnimalInSeasonAsync(string seasonId, string participationId, AnimalInSeason animalInSeason)
    {
        lock (_lock)
        {
            var existing = _animalsInSeasons.FirstOrDefault(a => a.Id == participationId && a.SeasonId == seasonId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Animal participation with id {participationId} not found in season {seasonId}");
            }

            animalInSeason.Id = participationId;
            animalInSeason.SeasonId = seasonId;
            animalInSeason.AnimalId = existing.AnimalId;
            animalInSeason.CreatedAt = existing.CreatedAt;
            animalInSeason.UpdatedAt = DateTime.UtcNow;

            _animalsInSeasons.Remove(existing);
            _animalsInSeasons.Add(animalInSeason);
            
            return Task.FromResult(animalInSeason);
        }
    }

    public Task<bool> RemoveAnimalFromSeasonAsync(string seasonId, string participationId)
    {
        lock (_lock)
        {
            var animalInSeason = _animalsInSeasons.FirstOrDefault(a => a.Id == participationId && a.SeasonId == seasonId);
            if (animalInSeason == null)
            {
                return Task.FromResult(false);
            }

            _animalsInSeasons.Remove(animalInSeason);
            return Task.FromResult(true);
        }
    }
}
