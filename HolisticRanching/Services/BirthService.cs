using HolisticRanching.Models;
using HolisticRanching.DTOs;

namespace HolisticRanching.Services;

public class BirthService : IBirthService
{
    private readonly List<Birth> _births = new();
    private readonly IAnimalService _animalService;
    private readonly IMatingSeasonService _seasonService;
    private readonly object _lock = new();
    private readonly Dictionary<string, int> _seasonOffspringCounters = new();

    public BirthService(IAnimalService animalService, IMatingSeasonService seasonService)
    {
        _animalService = animalService;
        _seasonService = seasonService;
    }

    public async Task<BirthResponse> CreateBirthAsync(CreateBirthRequest request)
    {
        lock (_lock)
        {
            var season = _seasonService.GetMatingSeasonByIdAsync(request.SeasonId).Result;
            if (season == null)
            {
                throw new KeyNotFoundException($"Mating season with id {request.SeasonId} not found");
            }

            var birth = new Birth
            {
                Id = Guid.NewGuid().ToString(),
                SeasonId = request.SeasonId,
                MotherId = request.MotherId,
                FatherId = request.FatherId,
                BirthDate = request.BirthDate,
                NumberOfOffspring = request.NumberOfOffspring,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var offspringResults = new List<OffspringResult>();

            foreach (var offspringReq in request.Offspring)
            {
                var tagNumber = offspringReq.TagNumber;
                if (string.IsNullOrEmpty(tagNumber))
                {
                    tagNumber = GenerateTagNumber(request.SeasonId, season.Year);
                }

                var animal = new Animal
                {
                    TagNumber = tagNumber,
                    Sex = offspringReq.Sex,
                    Color = offspringReq.Color,
                    BirthDate = request.BirthDate,
                    MotherId = request.MotherId,
                    FatherId = request.FatherId,
                    MatingSeasonId = request.SeasonId,
                    Status = offspringReq.StatusAtBirth == "alive" ? "alive" : "deceased",
                    TerminationDate = offspringReq.StatusAtBirth == "alive" ? null : request.BirthDate
                };

                var createdAnimal = _animalService.CreateAnimalAsync(animal).Result;

                birth.Offspring.Add(new Offspring
                {
                    AnimalId = createdAnimal.Id,
                    TagNumber = createdAnimal.TagNumber,
                    Sex = createdAnimal.Sex,
                    Color = createdAnimal.Color,
                    StatusAtBirth = offspringReq.StatusAtBirth
                });

                offspringResults.Add(new OffspringResult
                {
                    Animal = createdAnimal,
                    StatusAtBirth = offspringReq.StatusAtBirth
                });
            }

            _births.Add(birth);

            return Task.FromResult(new BirthResponse
            {
                Birth = birth,
                Offspring = offspringResults
            }).Result;
        }
    }

    public Task<List<Birth>> GetBirthsAsync(string? seasonId = null, string? motherId = null, DateTime? updatedSince = null)
    {
        lock (_lock)
        {
            var query = _births.AsEnumerable();

            if (!string.IsNullOrEmpty(seasonId))
            {
                query = query.Where(b => b.SeasonId == seasonId);
            }

            if (!string.IsNullOrEmpty(motherId))
            {
                query = query.Where(b => b.MotherId == motherId);
            }

            if (updatedSince.HasValue)
            {
                query = query.Where(b => b.UpdatedAt >= updatedSince.Value);
            }

            var births = query.OrderByDescending(b => b.BirthDate).ToList();
            return Task.FromResult(births);
        }
    }

    public Task<Birth?> GetBirthByIdAsync(string id)
    {
        lock (_lock)
        {
            var birth = _births.FirstOrDefault(b => b.Id == id);
            return Task.FromResult(birth);
        }
    }

    private string GenerateTagNumber(string seasonId, int year)
    {
        if (!_seasonOffspringCounters.ContainsKey(seasonId))
        {
            _seasonOffspringCounters[seasonId] = 0;
        }

        _seasonOffspringCounters[seasonId]++;
        var sequence = _seasonOffspringCounters[seasonId];
        var yearSuffix = (year % 100).ToString("D2");
        
        return $"{yearSuffix}-{sequence:D3}";
    }
}
