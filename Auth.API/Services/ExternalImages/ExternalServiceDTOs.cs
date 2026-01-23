namespace Auth.API.Services.ExternalImages
{
    public class ExternalServiceDTOs
    {
        public class GetPaginatedImagesResponse
        {
            public List<ExternalImageDto> Images { get; set; } = new();
            public int TotalCount { get; set; }
        }

        public class ExternalImageDto
        {
            public int Id { get; set; }
            public string Url { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
 
            public string ThumbnailUrl { get; set; } = string.Empty;
        }
    }
}
