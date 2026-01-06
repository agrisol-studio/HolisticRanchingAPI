using Microsoft.AspNetCore.Mvc;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/media")]
public class MediaController : ControllerBase
{
    private readonly IPhotoService _photoService;

    public MediaController(IPhotoService photoService)
    {
        _photoService = photoService;
    }

    [HttpPost("photos")]
    public async Task<ActionResult<Photo>> UploadPhoto(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new DTOs.ApiError
            {
                Error = new DTOs.ErrorDetails
                {
                    Code = "validation_error",
                    Message = "No file provided"
                }
            });
        }

        using var stream = file.OpenReadStream();
        var photo = await _photoService.UploadPhotoAsync(stream, file.FileName);
        
        return CreatedAtAction(nameof(UploadPhoto), new { id = photo.Id }, photo);
    }
}
