using Auth.API.Helpers;
using Auth.API.Services.AuthService.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Auth.API.Pages.Auth;

public class ProfileModel : PageModel
{
    private readonly AuthHelpers _authHelpers;

    public ProfileDto? Profile { get; set; }
    public string? ErrorMessage { get; set; }

    public ProfileModel(AuthHelpers authHelpers)
    {
        _authHelpers = authHelpers;
    }

    // --- 1. INITIAL LOAD ---
    public async Task OnGetAsync()
    {
        if (!_authHelpers.IsUserLoggedIn())
        {
            ErrorMessage = "You are not logged in.";
            return;
        }

        var client = _authHelpers.GetAuthenticatedClient();
        var graphQLRequest = new
        {
            query = @"query GetProfile { profile { username email firstName lastName bio id
                        preferences { emailNotification profileVisibility }
                        userStats { postCount groupCount } } }"
        };

        try
        {
            var response = await client.PostAsJsonAsync("/graphql", graphQLRequest);
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            jsonOptions.Converters.Add(new JsonStringEnumConverter());

            var graphResponse = await response.Content.ReadFromJsonAsync<GraphQLResponse<ProfilePayload>>(jsonOptions);
            Profile = graphResponse?.Data?.profile;
        }
        catch (Exception ex) { ErrorMessage = ex.Message; }
    }

    // --- 2. UPDATE PROFILE (WITH WRAPPER) ---
    public async Task<IActionResult> OnPostUpdateProfileAsync([FromBody] ProfileUpdateWrapper wrapper)
    {
        // Validation: ensures the "input" key exists and fields match DTO rules
        if (wrapper?.Input == null || !ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return new JsonResult(new { message = "Invalid data format", errors }) { StatusCode = 400 };
        }

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        options.Converters.Add(new JsonStringEnumConverter());

        var client = _authHelpers.GetAuthenticatedClient();
        var graphQLRequest = new
        {
            query = @"mutation UpdateUserProfile($input: ProfileUpdateDtoInput!) {
                        updateUserDetails(input: $input) { message statusCode } }",
            variables = new { input = wrapper.Input } // wrapper.Input is the actual ProfileUpdateDto
        };

        var response = await client.PostAsJsonAsync("/graphql", graphQLRequest, options);
        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }

    // --- 3. UPLOAD AVATAR ---
    public async Task<IActionResult> OnPostUploadAvatarAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return new JsonResult(new { message = "No file selected" }) { StatusCode = 400 };

        var client = _authHelpers.GetAuthenticatedClient();
        if (!client.DefaultRequestHeaders.Contains("GraphQL-Preflight"))
            client.DefaultRequestHeaders.Add("GraphQL-Preflight", "1");

        using var content = new MultipartFormDataContent();
        var operations = JsonSerializer.Serialize(new
        {
            query = "mutation UploadAvatar($File: Upload!) { upload(file: $File) { message statusCode } }",
            variables = new { File = (string?)null }
        });
        var map = JsonSerializer.Serialize(new { file0 = new[] { "variables.File" } });

        content.Add(new StringContent(operations), "operations");
        content.Add(new StringContent(map), "map");
        content.Add(new StreamContent(file.OpenReadStream()), "file0", file.FileName);

        var response = await client.PostAsync("/graphql", content);
        return new ContentResult { Content = await response.Content.ReadAsStringAsync(), ContentType = "application/json", StatusCode = (int)response.StatusCode };
    }

    // --- 4. DELETE USER ---
    public async Task<IActionResult> OnPostDeleteUserAsync()
    {
        if (!_authHelpers.IsUserLoggedIn()) return Unauthorized();
        var client = _authHelpers.GetAuthenticatedClient();
        var request = new { query = "mutation DeleteUser { deleteUser { message statusCode } }" };

        var response = await client.PostAsJsonAsync("/graphql", request);
        if (response.IsSuccessStatusCode) _authHelpers.Logout();

        return new ContentResult { Content = await response.Content.ReadAsStringAsync(), ContentType = "application/json", StatusCode = (int)response.StatusCode };
    }

    public IActionResult OnPostLogoutAsync() { _authHelpers.Logout(); return RedirectToPage("/Auth/Login"); }

    // --- CLASSES ---
    public class GraphQLResponse<T> { public T? Data { get; set; } public List<GraphQLError>? Errors { get; set; } }
    public class GraphQLError { public string Message { get; set; } = string.Empty; }
    public class ProfilePayload { public ProfileDto? profile { get; set; } }

    // This wrapper ensures the JSON root "input" is bound correctly
    public class ProfileUpdateWrapper
    {
        [JsonPropertyName("input")]

        public ProfileUpdateDto Input { get; set; } = new();
    }
}