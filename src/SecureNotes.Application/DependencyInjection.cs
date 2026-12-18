using Microsoft.Extensions.DependencyInjection;
using SecureNotes.Application.Auth;
using SecureNotes.Application.Notes;

namespace SecureNotes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<INoteService, NoteService>();
        return services;
    }
}
