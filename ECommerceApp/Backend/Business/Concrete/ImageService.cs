using Microsoft.AspNetCore.Http;
using Shared;

using Business.Abstract;

namespace Business.Concrete;

public class ImageService : IImageService
{
    private readonly string _webRootPath;
    private static readonly string[] AllowedExtensions = { ".png", ".jpg", ".jpeg" };

    public ImageService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<ResponseDTO<string>> UploadAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return ResponseDTO<string>.Fail("Dosya seçilmedi.", 400);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return ResponseDTO<string>.Fail("Sadece png, jpg, jpeg uzantıları kabul edilir.", 400);
        }

        var uploadsFolder = Path.Combine(_webRootPath, "images");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return ResponseDTO<string>.Success($"/images/{fileName}", "Dosya yüklendi.");
    }
}