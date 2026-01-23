using System.Text.Json;
using static Auth.API.Services.ExternalImages.ExternalServiceDTOs;

namespace Auth.API.Services.ExternalImages
{
    public class ExternalImagesDatasource
    {
        private readonly HttpClient _httpClient;

        public ExternalImagesDatasource(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<GetPaginatedImagesResponse> GetPaginatedImagesAsync(
            int pageNumber,
            int pageSize)
        {
            var response = await _httpClient.GetAsync("/photos");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var allImages = JsonSerializer.Deserialize<List<ExternalImageDto>>(
                content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? new List<ExternalImageDto>();

            var paginatedImages = allImages
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new GetPaginatedImagesResponse
            {
                Images = paginatedImages,
                TotalCount = allImages.Count
            };
        }
    }
}
