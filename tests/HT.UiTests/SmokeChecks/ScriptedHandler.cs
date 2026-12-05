using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace HT.UiTests.SmokeChecks;

/// <summary>
/// A hand-written fake site for the smoke check (ADR 0006: no mocking library), with no network. Responses are
/// scripted per method and absolute URL without the query; a URL's last scripted response repeats, and anything
/// unscripted is 404. A response can also be chosen from the request's form fields (<see cref="OnForm"/>, slice 11: the
/// deactivated demo account's sign-in). Every request is recorded.
/// </summary>
public sealed class ScriptedHandler : HttpMessageHandler
{
    private readonly ConcurrentDictionary<string, Queue<Func<IReadOnlyDictionary<string, string>, HttpResponseMessage>>> _script = new();
    private readonly ConcurrentQueue<string> _requests = new();

    /// <summary>Every request so far, as <c>METHOD absolute-url</c>.</summary>
    public IReadOnlyList<string> Requests => [.. _requests];

    /// <summary>Scripts the responses of one method and URL, in order; the last one repeats.</summary>
    public ScriptedHandler On(HttpMethod method, string url, params Func<HttpResponseMessage>[] responses)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(responses);
        _script[Key(method, new Uri(url))] =
            new Queue<Func<IReadOnlyDictionary<string, string>, HttpResponseMessage>>(responses.Select(response => (Func<IReadOnlyDictionary<string, string>, HttpResponseMessage>)(_ => response())));
        return this;
    }

    /// <summary>Scripts one method and URL with a response chosen from the request's decoded form fields, for every request.</summary>
    public ScriptedHandler OnForm(HttpMethod method, string url, Func<IReadOnlyDictionary<string, string>, HttpResponseMessage> respond)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(respond);
        _script[Key(method, new Uri(url))] = new Queue<Func<IReadOnlyDictionary<string, string>, HttpResponseMessage>>([respond]);
        return this;
    }

    /// <summary>A 200 response with this HTML.</summary>
    public static Func<HttpResponseMessage> Html(string html) =>
        () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html, Encoding.UTF8, "text/html") };

    /// <summary>A response with this status and no content.</summary>
    public static Func<HttpResponseMessage> Status(HttpStatusCode status) => () => new HttpResponseMessage(status);

    /// <summary>A redirect with this status to this location.</summary>
    public static Func<HttpResponseMessage> Redirect(HttpStatusCode status, string location) =>
        () => new HttpResponseMessage(status) { Headers = { Location = new Uri(location, UriKind.RelativeOrAbsolute) } };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var uri = request.RequestUri ?? throw new InvalidOperationException("A request without a URI.");
        _requests.Enqueue($"{request.Method} {uri.AbsoluteUri}");

        if (!_script.TryGetValue(Key(request.Method, uri), out var responses))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound) { RequestMessage = request };
        }

        Func<IReadOnlyDictionary<string, string>, HttpResponseMessage> next;
        lock (responses)
        {
            next = responses.Count > 1 ? responses.Dequeue() : responses.Peek();
        }

        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        var response = next(FormFields(body));
        response.RequestMessage = request;
        return response;
    }

    /// <summary>The fields of a form body, decoded; a field named twice keeps its first value.</summary>
    private static Dictionary<string, string> FormFields(string body)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            fields.TryAdd(WebUtility.UrlDecode(parts[0]), parts.Length > 1 ? WebUtility.UrlDecode(parts[1]) : string.Empty);
        }

        return fields;
    }

    private static string Key(HttpMethod method, Uri uri) => $"{method} {uri.GetLeftPart(UriPartial.Path)}";
}
