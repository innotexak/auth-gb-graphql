using Auth.API.Services.AuthService.Dtos;
using Auth.API.Services.Google;
using Google.Apis.Drive.v3;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth.API.Services.AuthService
{
    [ExtendObjectType("Mutation")]
    public class AuthMutation
    {
        public async Task<NormalResponseDto> RegisterUser(
            RegisterDto input,
            [Service] AuthDatasource authDatasource,
            CancellationToken cancellationToken)
        {
            return await authDatasource.RegisterUserAsync(input, cancellationToken);
        }

       
        public async Task<NormalResponseWithDataDto<LoginResponseDto>> LoginUser(
            LoginDto input,
            [Service] AuthDatasource authDatasource,
            HttpContext context,
            CancellationToken cancellationToken)
        {
            
            var platformHeader = context.Request!.Headers["X-Platform"].FirstOrDefault();
            var isWeb = string.Equals(platformHeader, "web", StringComparison.OrdinalIgnoreCase);
           return await authDatasource.LoginUserAsync(input, isWeb, cancellationToken);
        }

        public async Task<TokenResponseDto> RefreshMyTokens(string refreshToken, ClaimsPrincipal user, [Service] AuthDatasource authDatasource)
        {
            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                             ?? user.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }

            Guid userId = Guid.Parse(currentUserId);
            return await authDatasource.ValidateAndIssueFreshTokens(userId, refreshToken);
        }


        [Authorize]
        public async Task<NormalResponseWithDataDto<LogoutResponseDto>> LogoutUser(
            [Service] AuthDatasource authDatasource,
            HttpContext context
        )
        {
            await authDatasource.LogoutAsync(context);

            return new NormalResponseWithDataDto<LogoutResponseDto>
            {
                Message ="Logout successfully",
                StatusCode = 200,
            };
        }

        [Authorize]
        public async Task<NormalResponseDto> UpdateUserDetails(
            ProfileUpdateDto input,
            ClaimsPrincipal user,
            [Service] AuthDatasource authDatasource,
            HttpContext context)
        {
            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? user.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }

            Guid userId = Guid.Parse(currentUserId);

            return await authDatasource.UpdateUserDetails(input, userId);
        }

        [Authorize]
        public async Task<NormalResponseDto> DeleteUser(
            ClaimsPrincipal user,
            [Service] AuthDatasource authDatasource)
        {
            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                            ?? user.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }

            Guid userId = Guid.Parse(currentUserId);

            return await authDatasource.DeleteUserAsync(userId);
        }


        [Authorize]
        public async Task<NormalResponseDto> Upload(
             IFile file, 
             [Service] AuthDatasource authDatasource,
             [Service] GoogleDriveService driveService, 
             ClaimsPrincipal user)
        {
            var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? user.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }

            // Open the stream from the HotChocolate IFile
            using var stream = file.OpenReadStream();

            // Upload to Drive
            string fileUrl = await driveService.UploadFileAsync(stream, file.Name, file.ContentType);

            var input = new ProfileUpdateDto
            {
                Avatar = fileUrl
            };

            Guid userId = Guid.Parse(currentUserId);
            return await authDatasource.UpdateUserDetails(input, userId);
        }
    }
}
