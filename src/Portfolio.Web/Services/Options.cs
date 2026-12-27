namespace Portfolio.Web.Services;

public class StorageOptions
{
    public string Path { get; set; } = "App_Data";
}

public class SetupOptions
{
    public string? Code { get; set; }
}

public class SmtpOptions
{
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public bool UseTls { get; set; } = true;
    public string? User { get; set; }
    public string? Password { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(From) && !string.IsNullOrWhiteSpace(To);
}

public class LimitOptions
{
    public int LoginsPerMinute { get; set; } = 10;
    public int MessagesPerHour { get; set; } = 5;
    public int ViewsPerMinute { get; set; } = 60;
}
