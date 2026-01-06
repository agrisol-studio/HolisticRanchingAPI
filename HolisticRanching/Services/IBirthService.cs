using HolisticRanching.Models;
using HolisticRanching.DTOs;

namespace HolisticRanching.Services;

public interface IBirthService
{
    Task<BirthResponse> CreateBirthAsync(CreateBirthRequest request);
    Task<List<Birth>> GetBirthsAsync(string? seasonId = null, string? motherId = null, DateTime? updatedSince = null);
    Task<Birth?> GetBirthByIdAsync(string id);
}
