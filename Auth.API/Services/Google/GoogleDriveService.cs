using System.IO;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using GoogleFile = Google.Apis.Drive.v3.Data.File;
using GoogleUploadStatus = Google.Apis.Upload.UploadStatus;

namespace Auth.API.Services.Google
{
    public class GoogleDriveService: IGoogleDriveService
    {
        private readonly DriveService _service;
        private readonly string _folderId;

        public GoogleDriveService(IConfiguration configuration, IWebHostEnvironment env)
        {
            _folderId = configuration["AppSettings:GOOGLE_DRIVE_FOLDER_ID"]
       ?? throw new InvalidOperationException(
           "AppSettings:GOOGLE_DRIVE_FOLDER_ID is not configured."
       );
            // Uses System.IO
            string fileName = configuration["AppSettings:GOOGLE_DRIVE_CREDENTIALS_PATH"] ?? "google-service-account.json";
            string fullPath = System.IO.Path.Combine(env.ContentRootPath, fileName);
      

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
                // This ensures the file is created inside your shared folder
                Parents = new List<string> { _folderId }
            };

            // Initialize the create request
            var request = _service.Files.Create(fileMetadata, fileStream, contentType);

            // Request these fields to be returned in the ResponseBody
            request.Fields = "id, webViewLink, permissions";

            // Important for Shared Drives and shared folders
            request.SupportsAllDrives = true;

            // Execute the upload
            var uploadProgress = await request.UploadAsync();

            if (uploadProgress.Status == GoogleUploadStatus.Failed)
            {
                // This will print the exact reason if it fails again
                throw new Exception($"Google Drive Upload Error: {uploadProgress.Exception.Message}");
            }

            // The ResponseBody is populated only after a successful UploadAsync()
            var uploadedFile = request.ResponseBody;

            if (uploadedFile == null)
            {
                throw new Exception("Upload appeared to succeed, but the response body is empty.");
            }

            return uploadedFile.WebViewLink;
        }
    }
}