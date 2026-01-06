using HolisticRanching.Models;

namespace HolisticRanching.Services;

public interface INoteService
{
    Task<Note> CreateNoteAsync(string animalId, Note note);
    Task<List<Note>> GetNotesForAnimalAsync(string animalId, DateTime? fromDate = null, DateTime? toDate = null);
    Task<Note?> GetNoteByIdAsync(string animalId, string noteId);
    Task<Note> UpdateNoteAsync(string animalId, string noteId, Note note);
    Task<bool> DeleteNoteAsync(string animalId, string noteId);
}
