using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/mating-seasons")]
public class MatingSeasonsController : ControllerBase
{
    private readonly IMatingSeasonService _seasonService;

    public MatingSeasonsController(IMatingSeasonService seasonService)
    {
        _seasonService = seasonService;
    }

    [HttpGet]
    public async Task<ActionResult<List<MatingSeason>>> GetMatingSeasons([FromQuery] int? year = null)
    {
        var seasons = await _seasonService.GetMatingSeasonsAsync(year);
        return Ok(seasons);
    }

    [HttpPost]
    public async Task<ActionResult<MatingSeason>> CreateMatingSeason([FromBody] CreateMatingSeasonRequest request)
    {
        var season = new MatingSeason
        {
            Name = request.Name,
            Year = request.Year,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Location = request.Location
        };

        var created = await _seasonService.CreateMatingSeasonAsync(season);
        return CreatedAtAction(nameof(GetMatingSeasonById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MatingSeason>> GetMatingSeasonById(string id)
    {
        var season = await _seasonService.GetMatingSeasonByIdAsync(id);
        
        if (season == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Mating season with id {id} not found"
                }
            });
        }

        return Ok(season);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<MatingSeason>> UpdateMatingSeason(
        string id, 
        [FromBody] UpdateMatingSeasonRequest request)
    {
        var existing = await _seasonService.GetMatingSeasonByIdAsync(id);
        
        if (existing == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Mating season with id {id} not found"
                }
            });
        }

        if (request.Name != null) existing.Name = request.Name;
        if (request.Year != null) existing.Year = request.Year.Value;
        if (request.StartDate != null) existing.StartDate = request.StartDate.Value;
        if (request.EndDate != null) existing.EndDate = request.EndDate;
        if (request.Location != null) existing.Location = request.Location;

        var updated = await _seasonService.UpdateMatingSeasonAsync(id, existing);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMatingSeason(string id)
    {
        var deleted = await _seasonService.DeleteMatingSeasonAsync(id);
        
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Mating season with id {id} not found"
                }
            });
        }

        return NoContent();
    }

    [HttpGet("{seasonId}/animals")]
    public async Task<ActionResult<List<AnimalInSeason>>> GetAnimalsInSeason(string seasonId)
    {
        var animals = await _seasonService.GetAnimalsInSeasonAsync(seasonId);
        return Ok(animals);
    }

    [HttpPost("{seasonId}/animals")]
    public async Task<ActionResult<AnimalInSeason>> AddAnimalToSeason(
        string seasonId, 
        [FromBody] AddAnimalToSeasonRequest request)
    {
        try
        {
            var animalInSeason = new AnimalInSeason
            {
                AnimalId = request.AnimalId,
                Role = request.Role,
                ReproductiveStatus = request.ReproductiveStatus
            };

            var created = await _seasonService.AddAnimalToSeasonAsync(seasonId, animalInSeason);
            return CreatedAtAction(
                nameof(GetAnimalsInSeason), 
                new { seasonId = seasonId }, 
                created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = ex.Message
                }
            });
        }
    }

    [HttpPatch("{seasonId}/animals/{participationId}")]
    public async Task<ActionResult<AnimalInSeason>> UpdateAnimalInSeason(
        string seasonId,
        string participationId,
        [FromBody] UpdateAnimalInSeasonRequest request)
    {
        try
        {
            var existing = (await _seasonService.GetAnimalsInSeasonAsync(seasonId))
                .FirstOrDefault(a => a.Id == participationId);
                
            if (existing == null)
            {
                return NotFound(new ApiError
                {
                    Error = new ErrorDetails
                    {
                        Code = "not_found",
                        Message = $"Animal participation with id {participationId} not found in season {seasonId}"
                    }
                });
            }

            if (request.Role != null) existing.Role = request.Role;
            if (request.ReproductiveStatus != null) existing.ReproductiveStatus = request.ReproductiveStatus;

            var updated = await _seasonService.UpdateAnimalInSeasonAsync(seasonId, participationId, existing);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = ex.Message
                }
            });
        }
    }

    [HttpDelete("{seasonId}/animals/{participationId}")]
    public async Task<IActionResult> RemoveAnimalFromSeason(string seasonId, string participationId)
    {
        var deleted = await _seasonService.RemoveAnimalFromSeasonAsync(seasonId, participationId);
        
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Animal participation with id {participationId} not found in season {seasonId}"
                }
            });
        }

        return NoContent();
    }
}
