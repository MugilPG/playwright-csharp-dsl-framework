using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace PlaywrightDsl.Tests.Support;

/// <summary>
/// A tiny in-process payments API so the lifecycle workflows run anywhere, with no external service.
/// Rules: authorize only from created; capture only from authorized; refund at most what was captured.
/// </summary>
public sealed class MockPaymentsApi : IDisposable
{
    private sealed class Order { public string Id = ""; public decimal Amount, Refunded; public string Currency = "", Status = "created"; }

    private readonly HttpListener _listener = new();
    private readonly Dictionary<string, Order> _orders = new();
    private readonly object _lock = new();
    private int _next = 1000;
    public string Url { get; }

    public MockPaymentsApi()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0); probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port; probe.Stop();
        Url = $"http://127.0.0.1:{port}";
        _listener.Prefixes.Add(Url + "/");
        _listener.Start();
        _ = Task.Run(Loop);
    }

    private async Task Loop()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext c;
            try { c = await _listener.GetContextAsync(); } catch { return; }
            try { Handle(c); } catch (Exception e) { Reply(c, 500, new { error = e.Message }); }
        }
    }

    private void Handle(HttpListenerContext c)
    {
        var parts = c.Request.Url!.AbsolutePath.Trim('/').Split('/');
        var method = c.Request.HttpMethod;
        var body = new StreamReader(c.Request.InputStream).ReadToEnd();
        var json = string.IsNullOrWhiteSpace(body) ? default : JsonDocument.Parse(body).RootElement;
        lock (_lock)
        {
            if (parts[0] != "orders") { Reply(c, 404, new { error = "not found" }); return; }
            if (parts.Length == 1 && method == "POST")
            {
                var amount = json.ValueKind == JsonValueKind.Object && json.TryGetProperty("amount", out var a) ? a.GetDecimal() : 0;
                if (amount <= 0) { Reply(c, 400, new { error = "amount must be greater than 0" }); return; }
                var o = new Order { Id = "ORD-" + _next++, Amount = amount, Currency = json.TryGetProperty("currency", out var cur) ? cur.GetString()! : "INR" };
                _orders[o.Id] = o; Reply(c, 201, View(o)); return;
            }
            if (parts.Length < 2 || !_orders.TryGetValue(parts[1], out var order)) { Reply(c, 404, new { error = "order not found" }); return; }
            if (parts.Length == 2 && method == "GET") { Reply(c, 200, View(order)); return; }
            var action = parts.Length == 3 ? parts[2] : "";
            switch (action)
            {
                case "authorize" when order.Status == "created": order.Status = "authorized"; Reply(c, 200, View(order)); return;
                case "capture" when order.Status == "authorized": order.Status = "captured"; Reply(c, 200, View(order)); return;
                case "refund" when order.Status is "captured" or "partially_refunded":
                    var amt = json.ValueKind == JsonValueKind.Object && json.TryGetProperty("amount", out var r) ? r.GetDecimal() : order.Amount - order.Refunded;
                    if (amt <= 0 || order.Refunded + amt > order.Amount) { Reply(c, 422, new { error = "refund exceeds captured amount" }); return; }
                    order.Refunded += amt; order.Status = order.Refunded == order.Amount ? "refunded" : "partially_refunded";
                    Reply(c, 200, View(order)); return;
                case "authorize" or "capture" or "refund": Reply(c, 409, new { error = $"cannot {action} an order that is {order.Status}" }); return;
            }
            Reply(c, 404, new { error = "not found" });
        }
    }

    private static object View(Order o) => new { id = o.Id, amount = o.Amount, currency = o.Currency, status = o.Status, refunded = o.Refunded };

    private static void Reply(HttpListenerContext c, int status, object payload)
    {
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
        c.Response.StatusCode = status; c.Response.ContentType = "application/json"; c.Response.ContentLength64 = bytes.Length;
        c.Response.OutputStream.Write(bytes); c.Response.Close();
    }

    public void Dispose() { _listener.Stop(); _listener.Close(); }
}
