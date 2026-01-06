using HolisticRanching.Models;

namespace HolisticRanching.Services;

public interface IPhotoService
{
    Task<Photo> UploadPhotoAsync(Stream photoStream, string fileName);
}
