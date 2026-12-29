using Microsoft.AspNetCore.Http;
using Shared;

namespace Business.Abstract;

public interface IImageService
{
    Task<ResponseDTO<string>> UploadAsync(IFormFile file, CancellationToken cancellationToken = default);
}