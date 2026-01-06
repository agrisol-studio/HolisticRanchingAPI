using HolisticRanching.Models;

namespace HolisticRanching.Services;

public class ReferenceDataService : IReferenceDataService
{
    private readonly List<Breed> _breeds = new();
    private readonly List<Owner> _owners = new();
    private readonly List<NoteTag> _noteTags = new();
    private readonly object _lock = new();

    public Task<List<Breed>> GetBreedsAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_breeds.ToList());
        }
    }

    public Task<Breed> CreateBreedAsync(Breed breed)
    {
        lock (_lock)
        {
            breed.Id = Guid.NewGuid().ToString();
            _breeds.Add(breed);
            return Task.FromResult(breed);
        }
    }

    public Task<Breed> UpdateBreedAsync(string id, Breed breed)
    {
        lock (_lock)
        {
            var existing = _breeds.FirstOrDefault(b => b.Id == id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Breed with id {id} not found");
            }

            breed.Id = id;
            _breeds.Remove(existing);
            _breeds.Add(breed);
            
            return Task.FromResult(breed);
        }
    }

    public Task<bool> DeleteBreedAsync(string id)
    {
        lock (_lock)
        {
            var breed = _breeds.FirstOrDefault(b => b.Id == id);
            if (breed == null)
            {
                return Task.FromResult(false);
            }

            _breeds.Remove(breed);
            return Task.FromResult(true);
        }
    }

    public Task<List<Owner>> GetOwnersAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_owners.ToList());
        }
    }

    public Task<Owner> CreateOwnerAsync(Owner owner)
    {
        lock (_lock)
        {
            owner.Id = Guid.NewGuid().ToString();
            _owners.Add(owner);
            return Task.FromResult(owner);
        }
    }

    public Task<Owner> UpdateOwnerAsync(string id, Owner owner)
    {
        lock (_lock)
        {
            var existing = _owners.FirstOrDefault(o => o.Id == id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Owner with id {id} not found");
            }

            owner.Id = id;
            _owners.Remove(existing);
            _owners.Add(owner);
            
            return Task.FromResult(owner);
        }
    }

    public Task<bool> DeleteOwnerAsync(string id)
    {
        lock (_lock)
        {
            var owner = _owners.FirstOrDefault(o => o.Id == id);
            if (owner == null)
            {
                return Task.FromResult(false);
            }

            _owners.Remove(owner);
            return Task.FromResult(true);
        }
    }

    public Task<List<NoteTag>> GetNoteTagsAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_noteTags.ToList());
        }
    }

    public Task<NoteTag> CreateNoteTagAsync(NoteTag tag)
    {
        lock (_lock)
        {
            tag.Id = Guid.NewGuid().ToString();
            _noteTags.Add(tag);
            return Task.FromResult(tag);
        }
    }

    public Task<NoteTag> UpdateNoteTagAsync(string id, NoteTag tag)
    {
        lock (_lock)
        {
            var existing = _noteTags.FirstOrDefault(t => t.Id == id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Note tag with id {id} not found");
            }

            tag.Id = id;
            _noteTags.Remove(existing);
            _noteTags.Add(tag);
            
            return Task.FromResult(tag);
        }
    }

    public Task<bool> DeleteNoteTagAsync(string id)
    {
        lock (_lock)
        {
            var tag = _noteTags.FirstOrDefault(t => t.Id == id);
            if (tag == null)
            {
                return Task.FromResult(false);
            }

            _noteTags.Remove(tag);
            return Task.FromResult(true);
        }
    }
}
