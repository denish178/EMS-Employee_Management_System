
using System.Security.Claims;

namespace EmployeeManagement.API.Middleware;

public class PasswordChangeMiddleware
{
    private readonly RequestDelegate _next;

    public PasswordChangeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var mustChangePassword = context.User
            .FindFirst("must_change_password")?.Value;

        var isChangePasswordEndpoint =
            context.Request.Path.Equals(
                "/api/Auth/change-password",
                StringComparison.OrdinalIgnoreCase)
            && HttpMethods.IsPost(context.Request.Method);

        if (context.User.Identity?.IsAuthenticated == true
            && mustChangePassword == "true"
            && !isChangePasswordEndpoint)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(new
            {
                message = "You must change your temporary password before accessing this resource."
            });

            return;
        }

        await _next(context);
    }
}
