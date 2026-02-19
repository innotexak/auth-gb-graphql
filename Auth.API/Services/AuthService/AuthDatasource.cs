using Auth.API.Data;
using Auth.API.Entities;
using Auth.API.Enums;
using Auth.API.ErrorHandling.Exceptions;
using Auth.API.Helpers;
using Azure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using Auth.API.Entities;
using Auth.API.Services.AuthService.Dtos;

namespace Auth.API.Services.AuthService
{


    public class AuthDatasource
    {
        private readonly AuthDBContext _dbContext;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly ILogger<AuthDatasource> __authLogger;
        private readonly IHttpContextAccessor _httpContext;
        private readonly AuthHelpers _authHelpers;
        private readonly ITokenService _tokenService;

        public AuthDatasource(
            AuthDBContext dbContext,
            ILogger<AuthDatasource> authLogger,
            IHttpContextAccessor httpContext,
            AuthHelpers authHelpers,
            ITokenService tokenService
            
            )
        {
            _dbContext = dbContext;
            _passwordHasher = new PasswordHasher<User>();
            __authLogger = authLogger;
            _httpContext = httpContext;
            _authHelpers= authHelpers;
            _tokenService = tokenService;

        }

        public async Task<NormalResponseDto> RegisterUserAsync(
           RegisterDto input,
           CancellationToken cancellationToken)
        {
            if (await _dbContext.Users.AnyAsync(
                u => u.Username == input.Username || u.Email == input.Email,
                cancellationToken))
            {
                return new NormalResponseDto
                {
                    Message = "Username or Email already exists",
                    StatusCode = 400
                };
            }

            try
            {
                var userId = Guid.NewGuid();


          
                var user = new User
                {
                    Id = userId,
                    Username = input.Username,
                    Email = input.Email,
                    Avatar = "default-avatar.png",
                    Bio = "I am a staff",

                    Preferences = new UserPreferences
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId, 
                        ProfileVisibility = ProfileVisibilityEnum.Public,
                        EmailNotification = true
                    },

                    Authentication = new Authentication
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId, // 🔑 explicit FK
                        Role = "User"
                    }
                };

                user.Password = _passwordHasher.HashPassword(user, input.Password);

                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return new NormalResponseDto
                {
                    Message = "User registered successfully",
                    StatusCode = 201
                };
            }
            catch (DbUpdateException ex)
            {
                throw new GraphQLException(
                    $"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        //validate refreshtoken
        public async Task<TokenResponseDto> ValidateAndIssueFreshTokens(Guid userId, string refreshToken)
        {
            
            var validatedUser = await _tokenService.ValidateRefreshTokenAsync(userId, refreshToken);
            if (validatedUser == null)
                throw new UnauthorizedAccessException("Invalid or expired refresh token");


            return await _tokenService.GenerateTokens(validatedUser!);
        }


        //Login user
        public async Task<NormalResponseWithDataDto<LoginResponseDto>> LoginUserAsync(
            LoginDto input, 
            bool isWeb, 
            CancellationToken cancellationToken
            )
        {
            var response = new NormalResponseWithDataDto<LoginResponseDto>();
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == input.Username);

            if (user == null)
            {
                response.Message = "Invalid credentials";
                response.StatusCode = 401;
                response.Data = null;
                return response;
            }

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, input.Password);
            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                throw new UserInputException("Invalid password");
            }

            //Cookie base Web login
            if (isWeb)
            {
                var resultPayload = await SetCookieAndGetResponsePayloadAsync(user, _httpContext);
                response.Message = "Login successfful. Cookie set";
                response.StatusCode = 200;
                response.Data = resultPayload;
                return response;
            }
      
                //Authorization base mobile app login (return user tokens and details)
                var tokens =await  _tokenService.GenerateTokens(user);

                response.Message = "Login successful";
                response.StatusCode = 200;
                response.Data = new LoginResponseDto
                {
                    Tokens = tokens,
                    UserId = user.Id.ToString(),
                    Username = user.Username,
                    Email = user.Email
                };

                return response;
             
        }

        //Set cookie for web
        public async Task<LoginResponseDto> SetCookieAndGetResponsePayloadAsync(User user, IHttpContextAccessor httpContext)
        {

      
            var principal = GenerateClaimsPrincipal(user);
            var authProperties = new AuthenticationProperties
            {
  
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
                AllowRefresh = true
            };

            await httpContext.HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);

            return new LoginResponseDto
            {
                UserId = user.Id.ToString(),
                Username = user.Username,
                Email = user.Email
            };
        }

        //Logout user
        public async Task LogoutAsync(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

        }



        //User profile
        public async Task<ProfileDto> GetProfileAsync(string userId, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(userId, out var userGuid))
            {
                throw new NotFoundException("Invalid user ID format");
            }

            
            var user = await _dbContext.Users
                .Include(u => u.Preferences)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userGuid, cancellationToken);

            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            var postCount = await _dbContext.Posts.CountAsync(p => p.UserId == userGuid, cancellationToken);
            var groupCount = await _dbContext.Groups.CountAsync(ug => ug.UserId == userGuid, cancellationToken);

            return new ProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Bio = user.Bio,
                Avatar = user.Avatar,
                Preferences = new PrefereceDto
                {
                    ProfileVisibility = user.Preferences?.ProfileVisibility ?? ProfileVisibilityEnum.Public,
                    EmailNotification = user.Preferences?.EmailNotification ?? true
                },
                UserStats = new UserStatistics
                {
                    PostCount = postCount,
                    GroupCount = groupCount
                }
            };
        }
       
        //Using listing
        public async Task<List<User>> GetAllUsersAsync(string? excludeUserId )
        {
            var query = _dbContext.Users.AsQueryable();
           
            if (excludeUserId != null)
            {
                
                var currentUserId = new Guid(excludeUserId);
                query = query.Where(u => u.Id != currentUserId);
            }

            return await query
                .OrderBy(u => u.Username)
                .ToListAsync();
        }


        //Update user details
        public async Task<NormalResponseDto> UpdateUserDetails(
            ProfileUpdateDto input,
            Guid userId)
        {
            var user = await _dbContext.Users
                .Include(u => u.Preferences) // 🔑 REQUIRED for 1:1 update
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new NormalResponseDto
                {
                    Message = "User not found",
                    StatusCode = 404
                };
            }

            // ===============================
            // BASIC USER FIELDS
            // ===============================

            if (!string.IsNullOrWhiteSpace(input.FirstName))
                user.FirstName = input.FirstName;

            if (!string.IsNullOrWhiteSpace(input.LastName))
                user.LastName = input.LastName;

            if (!string.IsNullOrWhiteSpace(input.Avatar))
                user.Avatar = input.Avatar;

            if (!string.IsNullOrWhiteSpace(input.Bio))
                user.Bio = input.Bio;

            // ===============================
            // USER PREFERENCES (1:1)
            // ===============================

            if (input.Preferences != null)
            {
                // Only update what is allowed
                user.Preferences.ProfileVisibility = ProfileVisibilityEnum.Public; 
                user.Preferences.EmailNotification =(bool)(input.Preferences.EmailNotification == null
                        ? true
                        : input.Preferences.EmailNotification);
            }

            try
            {
                await _dbContext.SaveChangesAsync();

                return new NormalResponseDto
                {
                    Message = "Profile updated successfully",
                    StatusCode = 200
                };
            }
            catch (DbUpdateException ex)
            {
                return new NormalResponseDto
                {
                    Message = ex.InnerException?.Message ?? "Database update error",
                    StatusCode = 400
                };
            }
        }

        //Delete a user
        public async Task<NormalResponseDto> DeleteUserAsync(Guid UserId)
        {
            var user = await _dbContext.Users.FindAsync(UserId);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
                await _dbContext.SaveChangesAsync();
                return new NormalResponseDto { Message = "User deleted successfully", StatusCode = 200 };
            }

            return new NormalResponseDto { Message = "User not found", StatusCode = 404 };
        }




        //claim
        private ClaimsPrincipal GenerateClaimsPrincipal(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            return new ClaimsPrincipal(identity);
        }

    }
}
