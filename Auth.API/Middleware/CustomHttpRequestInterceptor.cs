using HotChocolate.AspNetCore;
using HotChocolate.Execution;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace Auth.API.Middleware
{
    public class CustomHttpRequestInterceptor : DefaultHttpRequestInterceptor
    {
        public override async ValueTask OnCreateAsync(
            HttpContext context,
            IRequestExecutor requestExecutor,
            OperationRequestBuilder requestBuilder,
            CancellationToken cancellationToken)
        {
            var config = context.RequestServices.GetRequiredService<IConfiguration>();
            var cookieName = config["AppSettings:COOKIENAME"] ?? ".AspNetCore.Cookies";

            if (context.User.Identity?.IsAuthenticated == true)
            {
                string? token = null;

                // ✅ Authorization header
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

                if (!string.IsNullOrEmpty(authHeader) &&
                    authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = authHeader["Bearer ".Length..].Trim();
                }

                // ✅ Cookie fallback
                if (string.IsNullOrEmpty(token))
                {
                    context.Request.Cookies.TryGetValue(cookieName, out token);
                }

                if (!string.IsNullOrEmpty(token))
                {
                    requestBuilder.SetGlobalState("token", token);
                }

                // ✅ pass ClaimsPrincipal
                requestBuilder.SetGlobalState("currentUser", context.User);

                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userId))
                {
                    requestBuilder.SetGlobalState("currentUserId", userId);
                }
            }

            await base.OnCreateAsync(context, requestExecutor, requestBuilder, cancellationToken);
        }
    }
}
