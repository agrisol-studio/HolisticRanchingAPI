using HolisticRanching.Models;

namespace HolisticRanching.Services;

public class PhotoService : IPhotoService
{
    private readonly string _photoStoragePath;

    public PhotoService()
    {
        _photoStoragePath = Path.Combine(Directory.GetCurrentDirectory(), "photos");
        Directory.CreateDirectory(_photoStoragePath);
    }

    public async Task<Photo> UploadPhotoAsync(Stream photoStream, string fileName)
    {
        var photoId = Guid.NewGuid().ToString();
        var extension = Path.GetExtension(fileName);
        var newFileName = $"{photoId}{extension}";
        var filePath = Path.Combine(_photoStoragePath, newFileName);

        using (var fileStream = File.Create(filePath))
        {
            await photoStream.CopyToAsync(fileStream);
        }

        var photo = new Photo
        {
            Id = photoId,
            Url = $"/photos/{newFileName}"
        };

        return photo;
    }
}
