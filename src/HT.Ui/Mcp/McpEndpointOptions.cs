namespace HT.Ui.Mcp;

internal sealed class McpEndpointOptions
{
    internal const string SectionKey = "Mcp:PublicOrigin";
    internal const string Path = "/mcp";

    private readonly Uri _origin;

    public McpEndpointOptions(string? configuredOrigin)
    {
        _origin = ReadOrigin(configuredOrigin)
            ?? throw new InvalidOperationException("Mcp:PublicOrigin must be a trusted HTTPS origin.");
        EndpointUri = new Uri(_origin, Path);
    }

    public Uri EndpointUri { get; }

    public bool AllowsOrigin(string? value) => _origin == ReadOrigin(value);

    private static Uri? ReadOrigin(string? raw)
    {
        if (raw is null || raw.Contains('@')
            || !Uri.TryCreate(raw, UriKind.Absolute, out var parsed)
            || parsed.Scheme != Uri.UriSchemeHttps
            || parsed.HostNameType == UriHostNameType.Unknown)
        {
            return null;
        }

        // Compare the original text so URI normalization cannot hide a path, query, or fragment.
        var authority = raw.EndsWith('/') ? raw[..^1] : raw;
        var canonical = parsed.GetLeftPart(UriPartial.Authority);
        return string.Equals(authority, canonical, StringComparison.OrdinalIgnoreCase)
            || (parsed.IsDefaultPort && string.Equals(authority, canonical + ":443", StringComparison.OrdinalIgnoreCase))
            ? parsed
            : null;
    }
}
