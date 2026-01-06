using HolisticRanching.Models;

namespace HolisticRanching.Services;

public interface IReferenceDataService
{
    Task<List<Breed>> GetBreedsAsync();
    Task<Breed> CreateBreedAsync(Breed breed);
    Task<Breed> UpdateBreedAsync(string id, Breed breed);
    Task<bool> DeleteBreedAsync(string id);
    
    Task<List<Owner>> GetOwnersAsync();
    Task<Owner> CreateOwnerAsync(Owner owner);
    Task<Owner> UpdateOwnerAsync(string id, Owner owner);
    Task<bool> DeleteOwnerAsync(string id);
    
    Task<List<NoteTag>> GetNoteTagsAsync();
    Task<NoteTag> CreateNoteTagAsync(NoteTag tag);
    Task<NoteTag> UpdateNoteTagAsync(string id, NoteTag tag);
    Task<bool> DeleteNoteTagAsync(string id);
}
