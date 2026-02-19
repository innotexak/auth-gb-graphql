using Auth.API.Data;
using Auth.API.Entities;
using Auth.API.ErrorHandling;
using Auth.API.Helpers;
using Auth.API.Middleware;
using Auth.API.Modules;
using Auth.API.Seed;
using Auth.API.Services.AuthService;
using Auth.API.Services.DmService;
using Auth.API.Services.ExternalImages;
using Auth.API.Services.Google;
using Auth.API.Services.PostService;
using Auth.API.Services.StreamService;
using HotChocolate.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StreamChat.Clients;
using System.Security.Claims;
using System.Text;
using User = Auth.API.Entities.User;


var builder = WebApplication.CreateBuilder(args);

// --------------------
// Database
// --------------------
builder.Services.AddDbContext<AuthDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// --------------------
// Razor Pages + HTTP
// --------------------
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();
builder.Services.AddScoped<AuthHelpers>();
builder.Services.AddScoped<AuthDatasource>();
builder.Services.AddScoped<PostDatasource>();
builder.Services.AddScoped<DmDatasource>();
builder.Services.AddHttpClient<ExternalImagesDatasource>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AppSettings:IMAGE_PLACEHOLDER_BASE_URL"]!);
});
//builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();



builder.Services.Configure<CookiePolicyOptions>(options =>
{
    // Ask for user consent for non-essential cookies
    options.CheckConsentNeeded = context => true;

    // Minimum SameSite policy
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});


// --------------------
// GraphQL
// --------------------
var modules = new GraphQLModules();
builder.Services.AddGraphQLServer()
    .ModifyRequestOptions(o =>
      {
          o.IncludeExceptionDetails = true;
      })
    .AddType<UploadType>()
    .AddErrorFilter<GraphQLErrorFilter>()
    .AddAuthorization()
    .AddHttpRequestInterceptor<CustomHttpRequestInterceptor>()
    .AddQueryType(d => d.Name("Query"))
    .AddTypes(modules.Queries) 
    .AddMutationType(d => d.Name("Mutation"))
    .AddTypes(modules.Mutations)
    .AddSubscriptionType(d => d.Name("Subscription"))
    .AddTypes(modules.Subscriptions)
    .AddType<DirectMessage>()
    .AddInMemorySubscriptions();


//Map google service to scope
builder.Services.AddScoped<IGoogleDriveService, GoogleDriveService>();

//Map token services 
builder.Services.AddScoped<ITokenService, TokenService>();
// --------------------
// Authentication
// --------------------
var jwtKey = Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:JWT_SECRET"]!);
var cookieName =  builder.Configuration["AppSettings:COOKIENAME"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "SMART_AUTH";
    options.DefaultChallengeScheme = "SMART_AUTH";
})
.AddPolicyScheme("SMART_AUTH", "JWT or Cookie", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        // Mobile JWT
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
      
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {

            return JwtBearerDefaults.AuthenticationScheme;
        }

        // Web cookie
        if (!string.IsNullOrEmpty(cookieName) && context.Request.Cookies.ContainsKey(cookieName))
        {
            return CookieAuthenticationDefaults.AuthenticationScheme;
        }

        // Fallback
        return JwtBearerDefaults.AuthenticationScheme;
    };
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
        NameClaimType = ClaimTypes.NameIdentifier,
     
    };
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Forbidden";
    options.Cookie.Name = cookieName;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy =  CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.None;
});


// -------------------- 
// Stream service
// --------------------
var apiKey = builder.Configuration["Stream:Stream_Api_Key"];
var apiSecret = builder.Configuration["Stream:Stream_Api_Secret"];


builder.Services.AddSingleton<IStreamClientFactory>(sp =>
    new StreamClientFactory(apiKey, apiSecret)
);
builder.Services.AddScoped<IStreamService, StreamService>();

// --------------------
// CORS Setup
// --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .SetIsOriginAllowed(_ => true) 
              .AllowCredentials();       
    });
});
// --------------------
// Build & Middleware
// --------------------
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage ();
}else
{
    app.UseExceptionHandler("/Error");
}
    app.UseCookiePolicy();
app.UseRouting();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();


//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AuthDBContext>();
//    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
//    await AdminSeeder.SeedSuperAdminAsync(db, hasher);
//}

app.UseCors();
app.MapRazorPages();
app.UseWebSockets();
app.MapGraphQL(); 

app.RunWithGraphQLCommands(args);

