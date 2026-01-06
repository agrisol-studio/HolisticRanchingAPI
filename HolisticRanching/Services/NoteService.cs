using HolisticRanching.Models;

namespace HolisticRanching.Services;

public class NoteService : INoteService
{
    private readonly List<Note> _notes = new();
    private readonly IAnimalService _animalService;
    private readonly object _lock = new();

    public NoteService(IAnimalService animalService)
    {
        _animalService = animalService;
    }

    public async Task<Note> CreateNoteAsync(string animalId, Note note)
    {
        var animal = await _animalService.GetAnimalByIdAsync(animalId);
        if (animal == null)
        {
            throw new KeyNotFoundException($"Animal with id {animalId} not found");
        }

        lock (_lock)
        {
            note.Id = Guid.NewGuid().ToString();
            note.AnimalId = animalId;
            note.CreatedAt = DateTime.UtcNow;
            note.UpdatedAt = DateTime.UtcNow;
            
            if (note.Date == default)
            {
                note.Date = DateTime.UtcNow;
            }

            _notes.Add(note);
            return note;
        }
    }

    public Task<List<Note>> GetNotesForAnimalAsync(string animalId, DateTime? fromDate = null, DateTime? toDate = null)
    {
        lock (_lock)
        {
            var query = _notes.Where(n => n.AnimalId == animalId);

            if (fromDate.HasValue)
            {
                query = query.Where(n => n.Date >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(n => n.Date <= toDate.Value);
            }

            var notes = query.OrderByDescending(n => n.Date).ToList();
            return Task.FromResult(notes);
        }
    }

    public Task<Note?> GetNoteByIdAsync(string animalId, string noteId)
    {
        lock (_lock)
        {
            var note = _notes.FirstOrDefault(n => n.Id == noteId && n.AnimalId == animalId);
            return Task.FromResult(note);
        }
    }

    public Task<Note> UpdateNoteAsync(string animalId, string noteId, Note note)
    {
        lock (_lock)
        {
            var existing = _notes.FirstOrDefault(n => n.Id == noteId && n.AnimalId == animalId);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Note with id {noteId} not found for animal {animalId}");
            }

            note.Id = noteId;
            note.AnimalId = animalId;
            note.CreatedAt = existing.CreatedAt;
            note.UpdatedAt = DateTime.UtcNow;

            _notes.Remove(existing);
            _notes.Add(note);
            
            return Task.FromResult(note);
        }
    }

    public Task<bool> DeleteNoteAsync(string animalId, string noteId)
    {
        lock (_lock)
        {
            var note = _notes.FirstOrDefault(n => n.Id == noteId && n.AnimalId == animalId);
            if (note == null)
            {
                return Task.FromResult(false);
            }

            _notes.Remove(note);
            return Task.FromResult(true);
        }
    }
}
