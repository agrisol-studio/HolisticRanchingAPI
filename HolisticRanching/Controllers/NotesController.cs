using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Models;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/animals/{animalId}/notes")]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Note>>> GetNotesForAnimal(
        string animalId,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var notes = await _noteService.GetNotesForAnimalAsync(animalId, fromDate, toDate);
        return Ok(notes);
    }

    [HttpPost]
    public async Task<ActionResult<Note>> CreateNote(
        string animalId,
        [FromBody] CreateNoteRequest request)
    {
        try
        {
            var note = new Note
            {
                Date = request.Date ?? DateTime.UtcNow,
                Text = request.Text,
                TagId = request.TagId,
                PhotoUrls = request.PhotoIds
            };

            var created = await _noteService.CreateNoteAsync(animalId, note);
            return CreatedAtAction(
                nameof(GetNoteById), 
                new { animalId = animalId, noteId = created.Id }, 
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

    [HttpGet("{noteId}")]
    public async Task<ActionResult<Note>> GetNoteById(string animalId, string noteId)
    {
        var note = await _noteService.GetNoteByIdAsync(animalId, noteId);
        
        if (note == null)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Note with id {noteId} not found for animal {animalId}"
                }
            });
        }

        return Ok(note);
    }

    [HttpPatch("{noteId}")]
    public async Task<ActionResult<Note>> UpdateNote(
        string animalId,
        string noteId,
        [FromBody] UpdateNoteRequest request)
    {
        try
        {
            var existing = await _noteService.GetNoteByIdAsync(animalId, noteId);
            
            if (existing == null)
            {
                return NotFound(new ApiError
                {
                    Error = new ErrorDetails
                    {
                        Code = "not_found",
                        Message = $"Note with id {noteId} not found for animal {animalId}"
                    }
                });
            }

            if (request.Date != null) existing.Date = request.Date.Value;
            if (request.Text != null) existing.Text = request.Text;
            if (request.TagId != null) existing.TagId = request.TagId;
            if (request.PhotoIds != null) existing.PhotoUrls = request.PhotoIds;

            var updated = await _noteService.UpdateNoteAsync(animalId, noteId, existing);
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

    [HttpDelete("{noteId}")]
    public async Task<IActionResult> DeleteNote(string animalId, string noteId)
    {
        var deleted = await _noteService.DeleteNoteAsync(animalId, noteId);
        
        if (!deleted)
        {
            return NotFound(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Note with id {noteId} not found for animal {animalId}"
                }
            });
        }

        return NoContent();
    }
}
