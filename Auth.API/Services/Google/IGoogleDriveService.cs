namespace Auth.API.Services.Google
{
    public interface IGoogleDriveService
    {
        Task<string> UploadFileAsync(Stream stream, string fileName, string contentType);
    }
}
    