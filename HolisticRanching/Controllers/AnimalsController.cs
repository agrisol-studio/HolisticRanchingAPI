using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/animals")]
public class AnimalsController : ControllerBase
{
    private readonly IAnimalService _animalService;

    public AnimalsController(IAnimalService animalService)
    {
        _animalService = animalService;
    }

    [HttpGet]
    public async Task<ActionResult<AnimalsListResponse>> GetAnimals(
        [FromQuery] string? tagNumber = null,
        [FromQuery] string? sex = null,
        [FromQuery] string? status = null,
        [FromQuery] string? breed = null,
        [FromQuery] DateTime? updatedSince = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var (items, total) = await _animalService.GetAnimalsAsync(
            tagNumber, sex, status, breed, updatedSince, page, pageSize);

        return Ok(new AnimalsListResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        });
    }

    [HttpPost]
    public async Task<ActionResult<Animal>> CreateAnimal([FromBody] CreateAnimalRequest request)
    {
        var animal = new Animal
        {
            TagNumber = request.TagNumber,
            Sex = request.Sex,
            BirthDate = request.BirthDate,
            Color = request.Color,
            BreedMix = request.BreedMix,
            Status = request.Status,
            OwnerId = request.OwnerId
        };

        if (request.ApproximateAgeMonths.HasValue && !request.BirthDate.HasValue)
        {
            animal.BirthDate = DateTime.UtcNow.AddMonths(-request.ApproximateAgeMonths.Value);
        }

        var created = await _animalService.CreateAnimalAsync(animal);
        return CreatedAtAction(nameof(GetAnimalById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Animal>> GetAnimalById(string id)
    {
        var animal = await _animalService.GetAnimalByIdAsync(id);
        
        if (animal == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Animal with id {id} not found"
                }
            });
        }

        return Ok(animal);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<Animal>> UpdateAnimal(string id, [FromBody] UpdateAnimalRequest request)
    {
        var existing = await _animalService.GetAnimalByIdAsync(id);
        
        if (existing == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Animal with id {id} not found"
                }
            });
        }

        if (request.TagNumber != null) existing.TagNumber = request.TagNumber;
        if (request.BirthDate != null) existing.BirthDate = request.BirthDate;
        if (request.MatingSeasonId != null) existing.MatingSeasonId = request.MatingSeasonId;
        if (request.Sex != null) existing.Sex = request.Sex;
        if (request.MotherId != null) existing.MotherId = request.MotherId;
        if (request.FatherId != null) existing.FatherId = request.FatherId;
        if (request.OwnerId != null) existing.OwnerId = request.OwnerId;
        if (request.Color != null) existing.Color = request.Color;
        if (request.BreedMix != null) existing.BreedMix = request.BreedMix;
        if (request.Status != null) existing.Status = request.Status;
        if (request.TerminationDate != null) existing.TerminationDate = request.TerminationDate;
        if (request.PhotoUrl != null) existing.PhotoUrl = request.PhotoUrl;
        if (request.SlaughterReady != null) existing.SlaughterReady = request.SlaughterReady.Value;
        if (request.SlaughterDate != null) existing.SlaughterDate = request.SlaughterDate;
        if (request.LiveWeightKg != null) existing.LiveWeightKg = request.LiveWeightKg;
        if (request.Grade != null) existing.Grade = request.Grade;
        if (request.CarcassWeightKg != null) existing.CarcassWeightKg = request.CarcassWeightKg;
        if (request.WeaningReady != null) existing.WeaningReady = request.WeaningReady;
        if (request.WeaningDate != null) existing.WeaningDate = request.WeaningDate;

        var updated = await _animalService.UpdateAnimalAsync(id, existing);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAnimal(string id)
    {
        var deleted = await _animalService.DeleteAnimalAsync(id);
        
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Animal with id {id} not found"
                }
            });
        }

        return NoContent();
    }
}
