using System.Text.Json;
using Microsoft.Playwright;

namespace PlaywrightDsl.Core.Dsl;

/// <summary>Fluent REST steps: build a request, add expectations, run it.</summary>
public sealed class ApiDsl
{
    private readonly IAPIRequestContext _ctx;
    private string _method = "GET", _path = "/";
    private object? _body;
    private readonly Dictionary<string, string> _headers = new();
    private readonly List<Action<int, JsonElement>> _checks = new();
    private ApiDsl(IAPIRequestContext ctx) => _ctx = ctx;

    public static ApiDsl Request(IAPIRequestContext ctx) => new(ctx);
    public ApiDsl Get(string path) { _method = "GET"; _path = path; return this; }
    public ApiDsl Post(string path, object body) { _method = "POST"; _path = path; _body = body; return this; }
    public ApiDsl Put(string path, object body) { _method = "PUT"; _path = path; _body = body; return this; }
    public ApiDsl Delete(string path) { _method = "DELETE"; _path = path; return this; }
    public ApiDsl WithHeader(string key, string value) { _headers[key] = value; return this; }
    public ApiDsl WithBearerToken(string token) => WithHeader("Authorization", $"Bearer {token}");

    public ApiDsl ShouldHaveStatus(int status)
    {
        _checks.Add((s, _) => { if (s != status) throw new Exception($"Expected HTTP {status} but got {s} for {_method} {_path}"); });
        return this;
    }

    /// <summary>Checks a value at a dotted path such as "address.city" or "0.id".</summary>
    public ApiDsl ShouldHaveJson(string dottedPath, object expected)
    {
        _checks.Add((_, json) =>
        {
            var el = json;
            foreach (var part in dottedPath.Split('.'))
                el = el.ValueKind == JsonValueKind.Array ? el[int.Parse(part)] : el.GetProperty(part);
            var actual = el.ValueKind == JsonValueKind.String ? el.GetString() : el.ToString();
            if (actual != Convert.ToString(expected))
                throw new Exception($"JSON '{dottedPath}': expected '{expected}' but was '{actual}'");
        });
        return this;
    }

    public ApiDsl ShouldHaveArrayLength(int length)
    {
        _checks.Add((_, json) =>
        {
            if (json.ValueKind != JsonValueKind.Array || json.GetArrayLength() != length)
                throw new Exception($"Expected an array of {length} items");
        });
        return this;
    }

    public async Task<JsonElement> ExecuteAsync()
    {
        var opts = new APIRequestContextOptions { Method = _method, Headers = _headers };
        if (_body != null) opts.DataObject = _body;
        var res = await _ctx.FetchAsync(_path, opts);
        JsonElement json = default;
        try { json = JsonDocument.Parse(await res.TextAsync()).RootElement.Clone(); } catch { }
        foreach (var c in _checks) c(res.Status, json);
        return json;
    }
}
