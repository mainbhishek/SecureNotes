using System.Text;
using SecureNotes.Application.Common.Interfaces;

namespace SecureNotes.Infrastructure.Email;

public sealed class FileAppEmailSender : IAppEmailSender
{
    private readonly string _folder;

    public FileAppEmailSender()
    {
        _folder = Path.Combine(AppContext.BaseDirectory, "App_Data", "emails");
        Directory.CreateDirectory(_folder);
    }

    public async Task<string> SendAsync(AppEmailMessage message, CancellationToken cancellationToken = default)
    {
        var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        var safeKind = string.IsNullOrWhiteSpace(message.Kind) ? "mail" : message.Kind.Trim().ToLowerInvariant();
        var fileName = $"{safeKind}-{stamp}-{Guid.NewGuid():N}.html";
        var path = Path.Combine(_folder, fileName);

        var html = $@"<!DOCTYPE html>
<html>
<head><meta charset=""utf-8""/><title>{System.Net.WebUtility.HtmlEncode(message.Subject)}</title></head>
<body>
  <p><strong>To:</strong> {System.Net.WebUtility.HtmlEncode(message.ToName)} &lt;{System.Net.WebUtility.HtmlEncode(message.ToEmail)}&gt;</p>
  <p><strong>Subject:</strong> {System.Net.WebUtility.HtmlEncode(message.Subject)}</p>
  <hr/>
  {message.HtmlBody}
</body>
</html>";

        await File.WriteAllTextAsync(path, html, Encoding.UTF8, cancellationToken);
        return path;
    }
}