
using static Auth.API.Services.ExternalImages.ExternalServiceDTOs;

namespace Auth.API.Services.ExternalImages
{
    [ExtendObjectType("Query")]
    public class ExternalImagesQuery
    {
        public async Task<GetPaginatedImagesResponse> GetPaginatedImages(
            int pageNumber,
            int pageSize,
            [Service] ExternalImagesDatasource apiDatasource
        )
        {
            return await apiDatasource.GetPaginatedImagesAsync(pageNumber, pageSize);
        }  
}
}
