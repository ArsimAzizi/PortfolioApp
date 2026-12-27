using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Portfolio.Web.Services;

public class SetupCode(IOptions<SetupOptions> options)
{
    private const string Letters = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    public string Value { get; } = string.IsNullOrWhiteSpace(options.Value.Code)
        ? $"{RandomNumberGenerator.GetString(Letters, 5)}-{RandomNumberGenerator.GetString(Letters, 5)}"
        : options.Value.Code.Trim();

    public bool Matches(string? candidate) => CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(Value.ToUpperInvariant())),
        SHA256.HashData(Encoding.UTF8.GetBytes((candidate ?? "").Trim().ToUpperInvariant())));
}
