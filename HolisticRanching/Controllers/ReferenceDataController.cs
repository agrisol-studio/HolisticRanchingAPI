using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1")]
public class ReferenceDataController : ControllerBase
{
    private readonly IReferenceDataService _referenceDataService;

    public ReferenceDataController(IReferenceDataService referenceDataService)
    {
        _referenceDataService = referenceDataService;
    }

    #region Breeds

    [HttpGet("breeds")]
    public async Task<ActionResult<List<Breed>>> GetBreeds()
    {
        var breeds = await _referenceDataService.GetBreedsAsync();
        return Ok(breeds);
    }

    [HttpPost("breeds")]
    public async Task<ActionResult<Breed>> CreateBreed([FromBody] CreateReferenceRequest request)
    {
        var breed = new Breed { Name = request.Name };
        var created = await _referenceDataService.CreateBreedAsync(breed);
        return CreatedAtAction(nameof(GetBreeds), new { id = created.Id }, created);
    }

    [HttpPatch("breeds/{id}")]
    public async Task<ActionResult<Breed>> UpdateBreed(string id, [FromBody] CreateReferenceRequest request)
    {
        try
        {
            var breed = new Breed { Name = request.Name };
            var updated = await _referenceDataService.UpdateBreedAsync(id, breed);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = ex.Message }
            });
        }
    }

    [HttpDelete("breeds/{id}")]
    public async Task<IActionResult> DeleteBreed(string id)
    {
        var deleted = await _referenceDataService.DeleteBreedAsync(id);
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = $"Breed with id {id} not found" }
            });
        }
        return NoContent();
    }

    #endregion

    #region Owners

    [HttpGet("owners")]
    public async Task<ActionResult<List<Owner>>> GetOwners()
    {
        var owners = await _referenceDataService.GetOwnersAsync();
        return Ok(owners);
    }

    [HttpPost("owners")]
    public async Task<ActionResult<Owner>> CreateOwner([FromBody] CreateReferenceRequest request)
    {
        var owner = new Owner { Name = request.Name };
        var created = await _referenceDataService.CreateOwnerAsync(owner);
        return CreatedAtAction(nameof(GetOwners), new { id = created.Id }, created);
    }

    [HttpPatch("owners/{id}")]
    public async Task<ActionResult<Owner>> UpdateOwner(string id, [FromBody] CreateReferenceRequest request)
    {
        try
        {
            var owner = new Owner { Name = request.Name };
            var updated = await _referenceDataService.UpdateOwnerAsync(id, owner);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = ex.Message }
            });
        }
    }

    [HttpDelete("owners/{id}")]
    public async Task<IActionResult> DeleteOwner(string id)
    {
        var deleted = await _referenceDataService.DeleteOwnerAsync(id);
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = $"Owner with id {id} not found" }
            });
        }
        return NoContent();
    }

    #endregion

    #region Note Tags

    [HttpGet("note-tags")]
    public async Task<ActionResult<List<NoteTag>>> GetNoteTags()
    {
        var tags = await _referenceDataService.GetNoteTagsAsync();
        return Ok(tags);
    }

    [HttpPost("note-tags")]
    public async Task<ActionResult<NoteTag>> CreateNoteTag([FromBody] CreateReferenceRequest request)
    {
        var tag = new NoteTag { Name = request.Name };
        var created = await _referenceDataService.CreateNoteTagAsync(tag);
        return CreatedAtAction(nameof(GetNoteTags), new { id = created.Id }, created);
    }

    [HttpPatch("note-tags/{id}")]
    public async Task<ActionResult<NoteTag>> UpdateNoteTag(string id, [FromBody] CreateReferenceRequest request)
    {
        try
        {
            var tag = new NoteTag { Name = request.Name };
            var updated = await _referenceDataService.UpdateNoteTagAsync(id, tag);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = ex.Message }
            });
        }
    }

    [HttpDelete("note-tags/{id}")]
    public async Task<IActionResult> DeleteNoteTag(string id)
    {
        var deleted = await _referenceDataService.DeleteNoteTagAsync(id);
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails { Code = "not_found", Message = $"Note tag with id {id} not found" }
            });
        }
        return NoContent();
    }

    #endregion
}

public class CreateReferenceRequest
{
    public string Name { get; set; } = string.Empty;
}
