using HolisticRanching.Models;

namespace HolisticRanching.Services;

public interface IMatingSeasonService
{
    Task<MatingSeason> CreateMatingSeasonAsync(MatingSeason season);
    Task<MatingSeason?> GetMatingSeasonByIdAsync(string id);
    Task<List<MatingSeason>> GetMatingSeasonsAsync(int? year = null);
    Task<MatingSeason> UpdateMatingSeasonAsync(string id, MatingSeason season);
    Task<bool> DeleteMatingSeasonAsync(string id);
    
    Task<AnimalInSeason> AddAnimalToSeasonAsync(string seasonId, AnimalInSeason animalInSeason);
    Task<List<AnimalInSeason>> GetAnimalsInSeasonAsync(string seasonId);
    Task<AnimalInSeason> UpdateAnimalInSeasonAsync(string seasonId, string participationId, AnimalInSeason animalInSeason);
    Task<bool> RemoveAnimalFromSeasonAsync(string seasonId, string participationId);
}
