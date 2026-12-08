namespace MedLink.Infrastructure.Identity;

public class EmailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 25;
    public string From { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public bool EnableSsl { get; set; }

    // اختياريين: Papercut مش بيحتاجهم، لكن أي خدمة حقيقية بتحتاجهم
    public string? UserName { get; set; }
    public string? Password { get; set; }
}