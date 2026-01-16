using System.IO;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using GoogleFile = Google.Apis.Drive.v3.Data.File;
using GoogleUploadStatus = Google.Apis.Upload.UploadStatus;

namespace Auth.API.Services.Google
{
    public class GoogleDriveService
    {
        private readonly DriveService _service;
        private readonly string _folderId;

        public GoogleDriveService(IConfiguration configuration, IWebHostEnvironment env)
        {
            _folderId = configuration["AppSettings:GOOGLE_DRIVE_FOLDER_ID"];

            // Uses System.IO
            string fileName = configuration["AppSettings:GOOGLE_DRIVE_CREDENTIALS_PATH"] ?? "google-service-account.json";
            string fullPath = System.IO.Path.Combine(env.ContentRootPath, fileName);

            System.Diagnostics.Debug.WriteLine($"file name:{fileName}, File Path :{fullPath}");
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Google credentials file not found at {fullPath}");
            }
            // Opens the stream safely
            using var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            var credential = GoogleCredential.FromFile(fullPath)
                                    .CreateScoped(DriveService.Scope.DriveFile);

            _service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Teihub"
            });
        }
        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            var fileMetadata = new GoogleFile()
            {
                Name = fileName,
                Parents = new List<string> { _folderId }
            };

            var request = _service.Files.Create(fileMetadata, fileStream, contentType);
            request.Fields = "id, webViewLink";

            var uploadProgress = await request.UploadAsync();

            if (uploadProgress.Status == GoogleUploadStatus.Failed)
            {
                throw new Exception($"Upload failed: {uploadProgress.Exception.Message}");
            }

            return request.ResponseBody.WebViewLink;
        }
    }
}