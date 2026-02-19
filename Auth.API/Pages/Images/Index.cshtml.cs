using Auth.API.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Auth.API.Pages.Images
{
    public class IndexModel : PageModel
    {
        private readonly AuthHelpers _authHelpers;

        public List<ImageItem> Images { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 8;
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public string ErrorMessage { get; set; }

        public IndexModel(AuthHelpers authHelpers)
        {
            _authHelpers = authHelpers;
        }

        public async Task OnGetAsync(int pageNumber = 1, int pageSize = 8)
        {
            try
            {
                PageNumber = pageNumber < 1 ? 1 : pageNumber;
                PageSize = pageSize < 1 ? 8 : pageSize;

                var client = _authHelpers.GetAuthenticatedClient();
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // GraphQL Request
                var graphQLRequest = new
                {
                    query = @"
                        query getImages($pageNumber:Int!, $pageSize:Int!) {
                          paginatedImages(pageNumber: $pageNumber, pageSize: $pageSize) {
                            totalCount
                            images {
                              id
                              thumbnailUrl
                              title
                              url
                            }
                          }
                        }
                    ",
                    variables = new { pageNumber = PageNumber, pageSize = PageSize }
                };

                // Post to GraphQL endpoint
                var result = await client.PostAsJsonAsync("graphql", graphQLRequest, options);

                if (!result.IsSuccessStatusCode)
                {
                    ErrorMessage = "Failed to load images. Please try again.";
                    return;
                }

                // Parse GraphQL Response
                var jsonResponse = await result.Content.ReadAsStringAsync();
                var graphResponse = JsonSerializer.Deserialize<GraphQLResponse<PaginatedImagesData>>(jsonResponse, options);

                // Check for GraphQL errors
                if (graphResponse?.Errors != null && graphResponse.Errors.Any())
                {
                    ErrorMessage = $"GraphQL Error: {string.Join(", ", graphResponse.Errors.Select(e => e.Message))}";
                    return;
                }

                // Extract data
                if (graphResponse?.Data?.PaginatedImages != null)
                {
                    TotalCount = graphResponse.Data.PaginatedImages.TotalCount;
                    TotalPages = (TotalCount + PageSize - 1) / PageSize;
                    Images = graphResponse.Data.PaginatedImages.Images ?? new List<ImageItem>();
                }
                else
                {
                    ErrorMessage = "No data returned from server.";
                }
            }
            catch (JsonException ex)
            {
                ErrorMessage = $"Failed to parse response: {ex.Message}";
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Network error: {ex.Message}";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Failed to load images. Please try again.";
            }
        }
    }

    // GraphQL Response Models
    public class GraphQLResponse<T>
    {
        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("errors")]
        public List<GraphQLError> Errors { get; set; }
    }

    public class GraphQLError
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("extensions")]
        public GraphQLErrorExtensions Extensions { get; set; }
    }

    public class GraphQLErrorExtensions
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }
    }

    public class PaginatedImagesData
    {
        [JsonPropertyName("paginatedImages")]
        public PaginatedImages PaginatedImages { get; set; }
    }

    public class PaginatedImages
    {
        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }

        [JsonPropertyName("images")]
        public List<ImageItem> Images { get; set; } = new();
    }

    public class ImageItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("thumbnailUrl")]
        public string ThumbnailUrl { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }
}