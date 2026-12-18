using Microsoft.Extensions.DependencyInjection;
using SecureNotes.Application.Auth;
using SecureNotes.Application.Notes;
using SecureNotes.Application.Notifications;
using SecureNotes.Application.Retros;

namespace SecureNotes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IRetroService, RetroService>();
        return services;
    }
}