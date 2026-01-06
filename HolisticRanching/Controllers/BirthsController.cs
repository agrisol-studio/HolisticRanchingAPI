using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/births")]
public class BirthsController : ControllerBase
{
    private readonly IBirthService _birthService;

    public BirthsController(IBirthService birthService)
    {
        _birthService = birthService;
    }

    [HttpPost]
    public async Task<ActionResult<BirthResponse>> CreateBirth([FromBody] CreateBirthRequest request)
    {
        try
        {
            var response = await _birthService.CreateBirthAsync(request);
            return CreatedAtAction(nameof(GetBirthById), new { id = response.Birth.Id }, response);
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
        catch (Exception ex)
        {
            return BadRequest(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "validation_error",
                    Message = ex.Message
                }
            });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<Birth>>> GetBirths(
        [FromQuery] string? seasonId = null,
        [FromQuery] string? motherId = null,
        [FromQuery] DateTime? updatedSince = null)
    {
        var births = await _birthService.GetBirthsAsync(seasonId, motherId, updatedSince);
        return Ok(births);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Birth>> GetBirthById(string id)
    {
        var birth = await _birthService.GetBirthByIdAsync(id);
        
        if (birth == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Birth with id {id} not found"
                }
            });
        }

        return Ok(birth);
    }
}
