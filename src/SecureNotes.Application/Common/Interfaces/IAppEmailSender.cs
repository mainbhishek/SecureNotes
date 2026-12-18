namespace SecureNotes.Application.Common.Interfaces;

public interface IAppEmailSender
{
    Task<string> SendAsync(AppEmailMessage message, CancellationToken cancellationToken = default);
}

public sealed class AppEmailMessage
{
    public required string ToEmail { get; init; }
    public required string ToName { get; init; }
    public required string Subject { get; init; }
    public required string HtmlBody { get; init; }
    public string? Kind { get; init; }
}